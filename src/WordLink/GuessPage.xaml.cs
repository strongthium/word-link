using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Strongthium.WordLink.App;

/// <summary>
/// The guessers' side: the 25 words, marked as they're picked, and the clue matched against the ones still in play.
/// Every change to the grid is saved at once (except in the sample); the clue isn't kept.
/// </summary>
public sealed partial class GuessPage : UserControl
{
    private readonly GuessBoard board;
    private readonly List<TileRow> tiles;

    public GuessPage()
    {
        InitializeComponent();
        board = Program.Sample ? GuessBoard.Sample() : App.Store.LoadGuess();
        tiles = board.Tiles.Select((tile, i) => new TileRow(tile, i)).ToList();
        Tiles.ItemsSource = tiles;
        NumberBox.ItemsSource = new[] { "Any" }.Concat(Enumerable.Range(1, 9).Select(n => n.ToString())).ToList();
        NumberBox.SelectedIndex = Program.Number is >= 1 and <= 9 ? Program.Number.Value : 0;
        if (Program.Clue is { } clue) ClueBox.Text = clue;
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
        board.NewGame();
        ClueBox.Clear();
        NumberBox.SelectedIndex = 0;
        AddNote.Visibility = Visibility.Collapsed;
        Changed();
        AddBox.Focus();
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
        if (Program.Sample) return;
        try
        {
            App.Store.SaveGuess(board);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            AddNote.Text = $"The board couldn't be saved: {e.Message}";
            AddNote.Visibility = Visibility.Visible;
        }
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
        AddNote.Text = leftOut == 0 ? "" : leftOut == 1 ? "The board holds 25 words, so 1 was left out." : $"The board holds 25 words, so {leftOut} were left out.";
        AddNote.Visibility = leftOut == 0 ? Visibility.Collapsed : Visibility.Visible;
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

    private void Clue_Changed(object sender, TextChangedEventArgs e) => Update();

    private void Number_Changed(object sender, SelectionChangedEventArgs e) => Update();

    /// <summary>Lights up what the clue points to. With a number, that many of the best fits are the ones to pick, and
    /// any other good fit is tinted; without one, the strong and likely fits are to pick and the weak ones tinted.</summary>
    private void Update()
    {
        if (Tiles is null || ClueBox is null) return;
        ClueHint.Visibility = ClueBox.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        Problem.Visibility = Rest.Visibility = Unknown.Visibility = Summary.Visibility = Visibility.Collapsed;
        Fits.ItemsSource = null;

        var clue = ClueBox.Text.Trim();
        if (clue.Length == 0)
        {
            foreach (var tile in tiles) tile.Show(Fit.None, 0, clue: false);
            return;
        }

        var search = Guesser.Rank(WordTable.Load(), board, clue);
        var number = NumberBox.SelectedIndex;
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
