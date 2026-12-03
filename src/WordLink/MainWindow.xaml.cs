using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Strongthium.WordLink.App;

/// <summary>
/// The board and the clue. Every change to the board is saved at once (except in the sample), so a game survives the
/// program being closed. Suggestions are found here, on the PC; Claude is asked only when Ask Claude is pressed.
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly Board board;
    private readonly List<GroupRow> groups =
    [
        new(Colour.Red, "Red", "Add red words: type or paste, then Enter"),
        new(Colour.Blue, "Blue", "Add blue words: type or paste, then Enter"),
        new(Colour.Neutral, "Neutral", "Add neutral words, then Enter"),
        new(Colour.Black, "Black", "Add the black word, then Enter"),
    ];
    private Window? about, settings;
    private CancellationTokenSource? asking;
    private bool loading = true;

    public MainWindow()
    {
        InitializeComponent();
        Logo.Source = App.Icon;
        Icon = App.Icon;
        RedTeam.Tag = Palette.Solid(Colour.Red);
        BlueTeam.Tag = Palette.Solid(Colour.Blue);

        board = Program.Sample ? Board.Sample() : App.Store.LoadBoard();
        if (Program.Team is { } team) board.Team = team;
        foreach (var word in board.Words) Group(word.Colour).Words.Add(new WordRow(word, Group(word.Colour)));
        foreach (var group in groups) group.Refresh();
        Groups.ItemsSource = groups;

        (board.Team == Colour.Blue ? BlueTeam : RedTeam).IsChecked = true;
        (board.Boldness switch { Boldness.Careful => Careful, Boldness.Bold => Bold, _ => Normal }).IsChecked = true;
        var guessing = Program.Guess || (!Program.Sample && App.Store.LoadSettings().View == "guess");
        (guessing ? GuessMode : GiveMode).IsChecked = true;
        loading = false;
        ShowClaudeState();

        Loaded += (_, _) =>
        {
            // The clues and Claude's answer come back with the board, as they were left.
            if (Program.Find) Find_Click(this, new RoutedEventArgs());
            else
            {
                if (board.CluesShown) ShowFound();
                if (board.ClaudeAnswer is { } answer) ShowClaudeCard(answer);
            }
            if (Program.AskClaude)
            {
                if (Guessing) GuessView.AskClaude();
                else Claude_Click(this, new RoutedEventArgs());
            }
            if (Program.ShowSettings) Settings_Click(this, new RoutedEventArgs());
            if (Program.ShowAbout) About_Click(this, new RoutedEventArgs());
        };
        Closed += (_, _) => asking?.Cancel();
    }

    private GroupRow Group(Colour colour) => groups.First(g => g.Colour == colour);

    private Colour Team => BlueTeam.IsChecked == true ? Colour.Blue : Colour.Red;

    private Boldness Boldness => Careful.IsChecked == true ? Boldness.Careful : Bold.IsChecked == true ? Boldness.Bold : Boldness.Normal;

    private void Save()
    {
        if (loading || Program.Sample) return;
        board.Team = Team;
        board.Boldness = Boldness;
        try
        {
            App.Store.SaveBoard(board);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Problem.Text = $"The board couldn't be saved: {e.Message}";
            Problem.Visibility = Visibility.Visible;
        }
    }

    /// <summary>The board changed: the old suggestions no longer hold.</summary>
    private void BoardChanged()
    {
        foreach (var group in groups) group.Refresh();
        ClearClues();
        Save();
    }

    private void ClearClues()
    {
        board.CluesShown = false;
        board.ClaudeAnswer = null;
        Clues.ItemsSource = null;
        Problem.Visibility = Unknown.Visibility = Visibility.Collapsed;
        ClaudeCard.Visibility = ClaudeProblem.Visibility = Visibility.Collapsed;
    }

    private void AddBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || sender is not TextBox { Tag: GroupRow group } box) return;
        e.Handled = true;
        var added = board.Add(group.Colour, box.Text);
        foreach (var word in added) group.Words.Add(new WordRow(word, group));
        box.Clear();
        if (added.Count > 0) BoardChanged();
    }

    /// <summary>The hint over an empty box goes once something's typed.</summary>
    private void AddBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is TextBox { Parent: Grid grid } box)
            foreach (var hint in grid.Children.OfType<TextBlock>()) hint.Visibility = box.Text.Length == 0 ? Visibility.Visible : Visibility.Hidden;
    }

    private void Word_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: WordRow row }) return;
        row.Toggle();
        BoardChanged();
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not FrameworkElement { DataContext: WordRow row }) return;
        board.Words.Remove(row.Word);
        row.Group.Words.Remove(row);
        BoardChanged();
    }

    private void NewBoard_Click(object sender, RoutedEventArgs e)
    {
        if (Guessing)
        {
            GuessView.NewBoard(this);
            return;
        }
        if (board.Words.Count == 0) return;
        if (MessageBox.Show(this, "Take every word off the board, to start a new game?", "New board", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;
        board.NewGame();
        foreach (var group in groups) group.Words.Clear();
        BoardChanged();
    }

    private bool Guessing => GuessMode.IsChecked == true;

    /// <summary>The clue-giver's side or the guessers': one shows in place of the other, and the choice is remembered.</summary>
    private void Side_Changed(object sender, RoutedEventArgs e)
    {
        var guessing = Guessing;
        GuessView.Visibility = guessing ? Visibility.Visible : Visibility.Collapsed;
        Groups.Visibility = CluePanel.Visibility = guessing ? Visibility.Collapsed : Visibility.Visible;
        Tagline.Text = guessing ? "Type in the 25 words, then the clue you were given." : "Type in the board by colour, then find a clue.";
        if (guessing && IsLoaded) GuessView.FocusStart();
        if (loading || Program.Sample) return;
        try
        {
            App.Store.SaveSettings(App.Store.LoadSettings() with { View = guessing ? "guess" : "give" });
        }
        catch (Exception problem) when (problem is IOException or UnauthorizedAccessException)
        {
        }
    }

    private void Choice_Changed(object sender, RoutedEventArgs e)
    {
        if (loading) return;
        ClearClues();
        Save();
    }

    private void Find_Click(object sender, RoutedEventArgs e)
    {
        ClearClues();
        ShowFound();
        board.CluesShown = true;
        Save();
    }

    /// <summary>Finds the clues for the board as it is, and lists them.</summary>
    private void ShowFound()
    {
        var search = ClueFinder.Find(WordTable.Load(), board, Team, Boldness);
        Clues.ItemsSource = search.Clues.Select((clue, rank) => new ClueRow(clue, rank)).ToList();
        if (search.Problem is { } problem)
        {
            Problem.Text = problem;
            Problem.Visibility = Visibility.Visible;
        }
        if (search.Unknown.Count > 0)
        {
            Unknown.Text = (search.Unknown.Count == 1 ? $"{search.Unknown[0]} isn't a word it knows, so it was left out."
                : $"{string.Join(", ", search.Unknown)} aren't words it knows, so they were left out.") + " Check the spelling, or ask Claude.";
            Unknown.Visibility = Visibility.Visible;
        }
    }

    private void ShowClaudeState()
    {
        var ready = Program.Sample || App.AnthropicKey.Length > 0;
        ClaudeButton.IsEnabled = ready;
        ClaudeNote.Text = Program.Sample ? "In the sample, Claude isn't asked."
            : ready ? "Sends the board's words to Claude, with your API key."
            : "Add your Anthropic API key in Settings to ask Claude.";
        GuessView.ShowClaudeState();
    }

    private async void Claude_Click(object sender, RoutedEventArgs e)
    {
        ClaudeCard.Visibility = ClaudeProblem.Visibility = Visibility.Collapsed;
        if (!board.Open.Any(w => w.Colour == Team))
        {
            ShowClaudeProblem($"There are no unguessed {Team.ToString().ToLowerInvariant()} words.");
            return;
        }
        if (Program.Sample)
        {
            ShowClaude(new ClaudeClue("lighthouse", 2, ["OCEAN", "SHADOW"], "Sample answer, made up for the sample: a lighthouse stands by the ocean and sweeps away shadows. ANCHOR is near it, so give only 2."));
            return;
        }
        asking?.Cancel();
        asking = new CancellationTokenSource();
        var cancel = asking.Token;
        ClaudeButton.IsEnabled = false;
        ClaudeBar.Visibility = Visibility.Visible;
        try
        {
            ShowClaude(await new ClaudeClueGiver(App.AnthropicKey).ClueAsync(board, Team, Boldness, cancel));
        }
        catch (ClaudeException problem)
        {
            ShowClaudeProblem(problem.Message);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            ClaudeBar.Visibility = Visibility.Collapsed;
            ShowClaudeState();
        }
    }

    private void ShowClaude(ClaudeClue clue)
    {
        ShowClaudeCard(clue);
        board.ClaudeAnswer = clue;
        Save();
    }

    private void ShowClaudeCard(ClaudeClue clue)
    {
        ClaudeWord.Text = clue.Clue;
        ClaudeCount.Text = clue.Number.ToString();
        ClaudeLinks.Text = clue.Links.Count > 0 ? "For " + string.Join(", ", clue.Links) : "";
        ClaudeReason.Text = clue.Reason;
        ClaudeCard.Visibility = Visibility.Visible;
    }

    private void ShowClaudeProblem(string text)
    {
        ClaudeProblem.Text = text;
        ClaudeProblem.Visibility = Visibility.Visible;
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (settings is null)
        {
            settings = new Window { Title = "Word Link settings", Icon = App.Icon, Owner = this, Width = 640, Height = 520, MinWidth = 480, MinHeight = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = new SettingsPage() };
            settings.Closed += (_, _) =>
            {
                settings = null;
                ShowClaudeState();
            };
            settings.Show();
        }
        else settings.Activate();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        if (about is null)
        {
            about = new Window { Title = "About Word Link", Icon = App.Icon, Owner = this, Width = 900, Height = 780, MinWidth = 560, MinHeight = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = new AboutPage() };
            about.Closed += (_, _) => about = null;
            about.Show();
        }
        else about.Activate();
    }
}
