using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Strongthium.WordLink.App;

/// <summary>
/// The guessers' side: the 25 words, marked as they're picked, and the clue matched against the ones still in play,
/// by the word table or by Claude. Every change, the clue and Claude's picks included, is saved at once (except in the
/// sample), so the game comes back as it was left.
/// </summary>
public sealed partial class GuessPage : UserControl
{
    private readonly GuessBoard board;
    private readonly List<TileRow> tiles;
    private readonly bool ready;
    private CancellationTokenSource? asking;

    public GuessPage()
    {
        InitializeComponent();
        board = Program.Sample ? GuessBoard.Sample() : App.Store.LoadGuess();
        tiles = board.Tiles.Select((tile, i) => new TileRow(tile, i)).ToList();
        Tiles.ItemsSource = tiles;
        NumberBox.ItemsSource = new[] { "Any" }.Concat(Enumerable.Range(1, 9).Select(n => n.ToString())).ToList();
        NumberBox.SelectedIndex = Program.Number is >= 1 and <= 9 ? Program.Number.Value : board.Number;
        ClueBox.Text = Program.Clue ?? board.Clue;
        (board.ClaudeAnswersClue ? ClaudeSource : BuiltInSource).IsChecked = true;
        ready = true;
        if (Program.Clue is not null || Program.Number is not null) ClueChanged();
        ShowCount();
        Update();
    }

    /// <summary>Where the keyboard starts: the box for words while the board isn't full, otherwise the clue.</summary>
    public void FocusStart() => (board.WordCount < GuessBoard.Size ? (Control)AddBox : ClueBox).Focus();

    /// <summary>New board: every word off, for the next game.</summary>
    public void NewBoard(Window owner)
    {
        if (board.WordCount == 0) return;
        if (MessageBox.Show(owner, "Take every word off the guess board, to start a new game?", "New board", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;
        asking?.Cancel();
        board.NewGame();
        ClueBox.Text = "";
        NumberBox.SelectedIndex = 0;
        Note("");
        Changed();
        AddBox.Focus();
    }

    /// <summary>Asks Claude, as the button does (for --claude).</summary>
    public void AskClaude() => Claude_Click(this, new RoutedEventArgs());

    /// <summary>Whether Claude can be asked: with an API key (or in the sample, which makes its answer up), a clue, and
    /// words still in play.</summary>
    public void ShowClaudeState()
    {
        var keyed = Program.Sample || App.AnthropicKey.Length > 0;
        var open = board.Tiles.Any(t => !t.IsEmpty && t.Mark is null);
        ClaudeButton.IsEnabled = keyed && asking is null && ClueBox.Text.Trim().Length > 0 && open;
        ClaudeNote.Text = Program.Sample ? "In the sample, Claude isn't asked."
            : !keyed ? "Add your Anthropic API key in Settings to ask Claude."
            : "Sends the words in play, what's been picked and the clue to Claude, with your API key.";
    }

    /// <summary>The grid changed: saved, counted and matched against the clue again.</summary>
    private void Changed()
    {
        Save();
        ShowCount();
        Update();
    }

    private void Save()
    {
        if (!ready || Program.Sample) return;
        try
        {
            App.Store.SaveGuess(board);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Note($"The board couldn't be saved: {e.Message}");
        }
    }

    private void Note(string text)
    {
        AddNote.Text = text;
        AddNote.Visibility = text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ShowCount()
    {
        var count = board.WordCount;
        WordCount.Text = $"{count} of {GuessBoard.Size} words";
        AddHint.Text = count < GuessBoard.Size
            ? "Add the board's words: type or paste them, then Enter"
            : "The board is full. Right-click a word to take it off.";
        AddHint.Visibility = AddBox.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
    }

    private void AddBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var (added, leftOut) = board.Add(AddBox.Text);
        AddBox.Clear();
        Note(leftOut == 0 ? "" : leftOut == 1 ? "The board holds 25 words, so 1 was left out." : $"The board holds 25 words, so {leftOut} were left out.");
        if (added > 0) Changed();
        if (board.WordCount == GuessBoard.Size) ClueBox.Focus();
    }

    private void AddBox_TextChanged(object sender, TextChangedEventArgs e) => AddHint.Visibility = AddBox.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;

    /// <summary>A click marks the next of blue, red, white, black, and not picked; on an empty tile, it's time to type.</summary>
    private void Tile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: TileRow row }) return;
        if (row.IsEmpty)
        {
            AddBox.Focus();
            return;
        }
        row.Tile.Mark = GuessBoard.Next(row.Tile.Mark);
        Changed();
    }

    private void Mark_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { DataContext: TileRow row, Tag: string tag } || row.IsEmpty) return;
        row.Tile.Mark = Enum.TryParse<Colour>(tag, out var colour) ? colour : null;
        Changed();
    }

    private void RemoveTile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem { DataContext: TileRow row } || row.IsEmpty) return;
        board.Remove(row.Index);
        Changed();
    }

    private void Clue_Changed(object sender, TextChangedEventArgs e) => ClueChanged();

    private void Number_Changed(object sender, SelectionChangedEventArgs e) => ClueChanged();

    /// <summary>The clue or its number changed: kept with the game, and Claude's picks dropped if they no longer answer it.</summary>
    private void ClueChanged()
    {
        if (!ready) return;
        board.Clue = ClueBox.Text;
        board.Number = Math.Max(NumberBox.SelectedIndex, 0);
        if (!board.ClaudeAnswersClue) board.ClaudeAnswer = null;
        ClaudeProblem.Visibility = Visibility.Collapsed;
        Save();
        Update();
    }

    private void Source_Changed(object sender, RoutedEventArgs e) => Update();

    private async void Claude_Click(object sender, RoutedEventArgs e)
    {
        ClaudeProblem.Visibility = Visibility.Collapsed;
        if (asking is not null || ClueBox.Text.Trim().Length == 0) return;
        asking = new CancellationTokenSource();
        var cancel = asking.Token;
        ClaudeBar.Visibility = Visibility.Visible;
        ShowClaudeState();
        try
        {
            var answer = Program.Sample ? SampleAnswer() : await new ClaudeGuesser(App.AnthropicKey).GuessAsync(board, cancel);
            // Only if the clue is still the one asked about, and the words haven't changed meanwhile.
            if (!cancel.IsCancellationRequested && ClueRules.Normalize(answer.Clue) == ClueRules.Normalize(board.Clue) && answer.Number == board.Number)
            {
                board.ClaudeAnswer = answer;
                Save();
                ClaudeSource.IsChecked = true;
            }
        }
        catch (ClaudeException problem)
        {
            ClaudeProblem.Text = problem.Message;
            ClaudeProblem.Visibility = Visibility.Visible;
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            asking.Dispose();
            asking = null;
            ClaudeBar.Visibility = Visibility.Collapsed;
            Update();
        }
    }

    /// <summary>In the sample, Claude isn't asked: its answer is the word table's best, said to be made up.</summary>
    private ClaudeGuess SampleAnswer()
    {
        var best = Guesser.Rank(WordTable.Load(), board, board.Clue).Guesses.Take(Math.Max(board.Number, 2) + 1).ToList();
        if (best.Count == 0) throw new ClaudeException("Claude picked no word that's still on the board; ask again.");
        return new ClaudeGuess(board.Clue.Trim(), board.Number, best.Select(g => new ClaudePick(g.Word, "Made up for the sample.")).ToList(),
            "Sample answer, made up for the sample: Claude isn't asked.");
    }

    /// <summary>Lights up what the clue points to, ranked by the word table or, once it has answered, by Claude. With a
    /// number, that many of the best are the ones to pick and the others are tinted; without one, the word table's
    /// strong and likely fits, or all of Claude's picks, are the ones to pick.</summary>
    private void Update()
    {
        if (!ready) return;
        ClueHint.Visibility = ClueBox.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        Problem.Visibility = Rest.Visibility = Unknown.Visibility = Summary.Visibility = Visibility.Collapsed;
        Fits.ItemsSource = null;
        ShowClaudeState();

        var clue = ClueBox.Text.Trim();
        SourceRow.Visibility = clue.Length > 0 && board.ClaudeAnswersClue ? Visibility.Visible : Visibility.Collapsed;
        if (clue.Length == 0)
        {
            foreach (var tile in tiles) tile.Show(Fit.None, 0, clue: false);
            return;
        }
        if (board.ClaudeAnswersClue && ClaudeSource.IsChecked == true) ShowClaudeRanking(board.ClaudeAnswer!);
        else ShowBuiltInRanking(clue);
    }

    private void ShowClaudeRanking(ClaudeGuess answer)
    {
        var number = board.Number;
        var tileOf = board.Tiles.Select((t, i) => (t, i)).Where(x => !x.t.IsEmpty).ToDictionary(x => ClueRules.Normalize(x.t.Text), x => x.i);
        var shown = new Dictionary<int, (Fit Fit, int Rank)>();
        var rows = new List<FitRow>();
        for (var r = 0; r < answer.Picks.Count; r++)
        {
            var pick = answer.Picks[r];
            var fit = number == 0 || r < number ? Fit.Pick : Fit.Maybe;
            var found = tileOf.TryGetValue(ClueRules.Normalize(pick.Word), out var i);
            var marked = found ? board.Tiles[i].Mark : null;
            if (found && marked is null) shown[i] = (fit, r + 1);
            var label = marked is { } m ? $"Picked: {(m == Colour.Neutral ? "white" : m.ToString().ToLowerInvariant())}" : fit == Fit.Pick ? "Pick" : "Maybe";
            rows.Add(new FitRow(r + 1, pick.Word, label, pick.Reason, 0, fit == Fit.Pick, faded: marked is not null));
        }
        foreach (var tile in tiles)
            if (shown.TryGetValue(tile.Index, out var s)) tile.Show(s.Fit, s.Rank, clue: true);
            else tile.Show(Fit.None, 0, clue: true);
        Fits.ItemsSource = rows;

        var picks = shown.Where(s => s.Value.Fit == Fit.Pick).OrderBy(s => s.Value.Rank).Select(s => board.Tiles[s.Key].Text).ToList();
        Summary.Text = picks.Count == 0 ? "Claude's picks are all marked now." : $"Claude would pick {string.Join(", ", picks)}.";
        Summary.Visibility = Visibility.Visible;
        if (answer.Advice.Length > 0)
        {
            Rest.Text = answer.Advice;
            Rest.Visibility = Visibility.Visible;
        }
    }

    private void ShowBuiltInRanking(string clue)
    {
        var search = Guesser.Rank(WordTable.Load(), board, clue);
        var number = board.Number;
        Fit FitOf(Guess guess) => number > 0
            ? guess.Rank <= number ? Fit.Pick : guess.Strength <= Strength.Likely ? Fit.Maybe : Fit.None
            : guess.Strength <= Strength.Likely ? Fit.Pick : guess.Strength == Strength.Weak ? Fit.Maybe : Fit.None;

        var fits = search.Guesses.ToDictionary(g => g.Tile, g => (Guess: g, Fit: FitOf(g)));
        foreach (var tile in tiles)
            if (fits.TryGetValue(tile.Index, out var fit)) tile.Show(fit.Fit, fit.Guess.Rank, clue: true);
            else tile.Show(Fit.None, 0, clue: true);

        var listed = search.Guesses.Where(g => FitOf(g) != Fit.None).ToList();
        if (listed.Count == 0) listed = search.Guesses.Take(3).ToList();
        Fits.ItemsSource = listed.Select(g => new FitRow(g, FitOf(g) == Fit.Pick)).ToList();

        var picks = search.Guesses.Where(g => FitOf(g) == Fit.Pick).ToList();
        if (search.Guesses.Count > 0)
        {
            Summary.Text = picks.Count == 0 ? "Nothing on the board fits it well. The closest are below."
                : (number > 0 ? "Pick " : picks.Count == 1 ? "The best fit: " : "The best fits: ") + string.Join(", ", picks.Select(p => p.Word))
                  + (picks.Any(p => p.Strength >= Strength.Weak) ? ". The last is a stretch." : ".");
            Summary.Visibility = Visibility.Visible;
        }
        var rest = search.Guesses.Count - listed.Count;
        if (rest > 0)
        {
            Rest.Text = rest == 1 ? "1 other word doesn't fit it." : $"{rest} other words don't fit it.";
            Rest.Visibility = Visibility.Visible;
        }
        if (search.Problem is { } problem)
        {
            Problem.Text = problem;
            Problem.Visibility = Visibility.Visible;
        }
        if (search.Unknown.Count > 0)
        {
            Unknown.Text = search.Unknown.Count == 1 ? $"{search.Unknown[0]} isn't a word it knows, so it was left out."
                : $"{string.Join(", ", search.Unknown)} aren't words it knows, so they were left out.";
            Unknown.Visibility = Visibility.Visible;
        }
    }
}
