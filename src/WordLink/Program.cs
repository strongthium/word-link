using System.Windows;

namespace Strongthium.WordLink.App;

/// <summary>
/// The command line: <c>--sample</c> shows a made-up board instead of the saved one, saves nothing and asks neither
/// GitHub nor Claude; <c>--theme light|dark</c> sets the look rather than following Windows; <c>--team blue</c>,
/// <c>--find</c>, <c>--claude</c>, <c>--about</c> and <c>--settings</c> open with that done; <c>--guess</c> opens
/// the guessers' side, with <c>--clue word</c> and <c>--number n</c> typed in (for the README's pictures).
/// <c>--data folder</c> keeps everything in that folder instead of %LOCALAPPDATA%. <c>--wait-for pid</c> is how an
/// update starts the new program.
/// </summary>
internal static class Program
{
    public static bool Sample { get; private set; }
    public static bool Find { get; private set; }
    public static bool AskClaude { get; private set; }
    public static bool ShowAbout { get; private set; }
    public static bool ShowSettings { get; private set; }
    public static Colour? Team { get; private set; }
    public static bool Guess { get; private set; }
    public static string? Clue { get; private set; }
    public static int? Number { get; private set; }
    public static string? DataFolder { get; private set; }

    [STAThread]
    private static int Main(string[] args)
    {
        string? theme = null;
        int? waitFor = null;
        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--sample": Sample = true; break;
                case "--find": Find = true; break;
                case "--claude": AskClaude = true; break;
                case "--about": ShowAbout = true; break;
                case "--settings": ShowSettings = true; break;
                case "--theme" when i + 1 < args.Length: theme = args[++i]; break;
                case "--team" when i + 1 < args.Length: Team = args[++i] == "blue" ? Colour.Blue : Colour.Red; break;
                case "--guess": Guess = true; break;
                case "--clue" when i + 1 < args.Length: Clue = args[++i]; break;
                case "--data" when i + 1 < args.Length: DataFolder = Path.GetFullPath(args[++i]); break;
                case "--number" when i + 1 < args.Length && int.TryParse(args[i + 1], out var number):
                    Number = number;
                    i++;
                    break;
                case "--wait-for" when i + 1 < args.Length && int.TryParse(args[i + 1], out var pid):
                    waitFor = pid;
                    i++;
                    break;
            }
        }

        // Updated: the copy that started this one is quitting, and its file can go once it has.
        Updater.Tidy(waitFor);

        var app = new App();
        app.InitializeComponent();
        app.ThemeMode = theme switch
        {
            "light" => ThemeMode.Light,
            "dark" => ThemeMode.Dark,
            _ => ThemeMode.System,
        };
        return app.Run();
    }
}
