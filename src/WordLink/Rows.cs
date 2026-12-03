using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace Strongthium.WordLink.App;

/// <summary>The four card colours, the same in light and dark. Each has its full colour (Solid), a tint for a word's
/// background (Fill) and a stronger one for its edge (Edge). The black word is solid black with a grey edge, and white
/// text (the Chip style's trigger), so that it shows in both themes.</summary>
public static class Palette
{
    /// <summary>What a clue points to, on the guess board: amber, which is none of the card colours.</summary>
    public static Brush Highlight { get; } = Frozen(Color.FromRgb(0xF2, 0xB0, 0x1E), 0xFF);

    public static Brush HighlightTint(byte alpha) => Frozen(Color.FromRgb(0xF2, 0xB0, 0x1E), alpha);

    public static Color Of(Colour colour) => colour switch
    {
        Colour.Red => Color.FromRgb(0xD1, 0x34, 0x38),
        Colour.Blue => Color.FromRgb(0x1F, 0x6F, 0xD0),
        Colour.Neutral => Color.FromRgb(0x8A, 0x88, 0x86),
        _ => Color.FromRgb(0x20, 0x1F, 0x1E),
    };

    public static Brush Solid(Colour colour) => Frozen(Of(colour), 0xFF);

    public static Brush Fill(Colour colour) => colour == Colour.Black ? Frozen(Color.FromRgb(0x14, 0x14, 0x14), 0xFF) : Frozen(Of(colour), 0x26);

    public static Brush Edge(Colour colour) => colour == Colour.Black ? Frozen(Color.FromRgb(0x8A, 0x88, 0x86), 0xFF) : Frozen(Of(colour), 0x80);

    private static Brush Frozen(Color color, byte alpha)
    {
        var brush = new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
        brush.Freeze();
        return brush;
    }
}

internal abstract class Row : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>A word on the board, as it's shown.</summary>
internal sealed class WordRow(BoardWord word, GroupRow group) : Row
{
    public BoardWord Word { get; } = word;
    public GroupRow Group { get; } = group;
    public string Text => Word.Text;
    public Brush Fill => Group.Fill;
    public Brush Edge => Group.Edge;
    public bool Guessed => Word.Guessed;
    public TextDecorationCollection? Strike => Word.Guessed ? TextDecorations.Strikethrough : null;
    public double Opacity => Word.Guessed ? 0.45 : 1;
    public string Tip => Word.Guessed ? "Guessed. Click to put it back in play." : "Click when it has been guessed.";

    public void Toggle()
    {
        Word.Guessed = !Word.Guessed;
        Changed(nameof(Guessed));
        Changed(nameof(Strike));
        Changed(nameof(Opacity));
        Changed(nameof(Tip));
    }
}

/// <summary>One colour's words, with the box to add more.</summary>
internal sealed class GroupRow(Colour colour, string name, string hint) : Row
{
    public Colour Colour { get; } = colour;
    public string Name { get; } = name;
    public string Hint { get; } = hint;
    public Brush Solid { get; } = Palette.Solid(colour);
    public Brush Fill { get; } = Palette.Fill(colour);
    public Brush Edge { get; } = Palette.Edge(colour);
    public ObservableCollection<WordRow> Words { get; } = [];

    public string Count
    {
        get
        {
            var guessed = Words.Count(w => w.Guessed);
            var words = Words.Count == 1 ? "1 word" : $"{Words.Count} words";
            return guessed == 0 ? words : $"{words}, {guessed} guessed";
        }
    }

    public Visibility EmptyHint => Words.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

    public void Refresh()
    {
        Changed(nameof(Count));
        Changed(nameof(EmptyHint));
    }
}

/// <summary>A suggested clue, as it's shown.</summary>
internal sealed class ClueRow(Clue clue, int rank)
{
    public string Word { get; } = clue.Word;
    public string Count { get; } = clue.Count.ToString();
    public string Links { get; } = string.Join(", ", clue.Links);
    public string Nearest { get; } = clue.Nearest.Length == 0 ? "" : $"Closest other word: {clue.Nearest} ({clue.NearestColour.ToString().ToLowerInvariant()})";
    public Brush NearestBrush { get; } = Palette.Solid(clue.NearestColour);
    public Visibility BlackWarning { get; } = clue.NearBlack ? Visibility.Visible : Visibility.Collapsed;
    public Visibility Best { get; } = rank == 0 ? Visibility.Visible : Visibility.Collapsed;
}

/// <summary>How a tile of the guess board stands against the clue: one to pick (ringed), one that might be (tinted),
/// or neither.</summary>
internal enum Fit { None, Pick, Maybe }

/// <summary>A tile of the guess board, as it's shown: its word, what it turned out to be (in that card's colour), and
/// how it fits the clue (amber, with its rank).</summary>
internal sealed class TileRow(GuessTile tile, int index) : Row
{
    private static readonly Brush PickTint = Palette.HighlightTint(0x40);
    private static readonly Brush MaybeTint = Palette.HighlightTint(0x1C);

    private bool clueShown;

    public GuessTile Tile { get; } = tile;
    public int Index { get; } = index;
    public Fit Fit { get; private set; }
    public int Rank { get; private set; }

    public string Text => Tile.Text;
    public bool IsEmpty => Tile.IsEmpty;
    public bool IsMarked => Tile.Mark is not null;
    public Brush? MarkFill => Tile.Mark switch { null => null, Colour.Black => Palette.Fill(Colour.Black), var mark => Palette.Solid(mark.Value) };
    public Brush? MarkEdge => Tile.Mark == Colour.Black ? Palette.Edge(Colour.Black) : null;
    public Thickness MarkEdgeThickness => Tile.Mark == Colour.Black ? new Thickness(1) : new Thickness(0);
    public string MarkName => Tile.Mark switch { Colour.Blue => "Blue", Colour.Red => "Red", Colour.Neutral => "White", Colour.Black => "Black", _ => "" };
    public Brush? Tint => Fit switch { Fit.Pick => PickTint, Fit.Maybe => MaybeTint, _ => null };
    public Thickness Ring => Fit == Fit.Pick ? new Thickness(3) : new Thickness(0);
    public Visibility RankVisible => Fit == Fit.None ? Visibility.Collapsed : Visibility.Visible;
    public string RankText => Rank.ToString();

    /// <summary>With a clue in, what it doesn't point to steps back: the words already picked, and the ones that don't
    /// fit.</summary>
    public double Opacity => !clueShown || IsEmpty ? 1 : IsMarked ? 0.7 : Fit == Fit.None ? 0.5 : 1;

    public string Name => IsEmpty ? $"Empty tile {Index + 1}" : IsMarked ? $"{Text}, {MarkName.ToLowerInvariant()}" : Text;

    public string Tip => IsEmpty ? "Empty: type the board's words in the box above."
        : IsMarked ? $"Turned out {MarkName.ToLowerInvariant()}. Click to change it, or right-click to choose."
        : "Click once it's picked, to mark what it turned out to be. Right-click to choose.";

    /// <summary>Shows how the tile fits the clue (or that there's no clue); everything about it is drawn again.</summary>
    public void Show(Fit fit, int rank, bool clue)
    {
        Fit = fit;
        Rank = rank;
        clueShown = clue;
        foreach (var name in new[] { nameof(Text), nameof(IsEmpty), nameof(IsMarked), nameof(MarkFill), nameof(MarkEdge), nameof(MarkEdgeThickness),
                     nameof(MarkName), nameof(Tint), nameof(Ring), nameof(RankVisible), nameof(RankText), nameof(Opacity), nameof(Name), nameof(Tip) })
            Changed(name);
    }
}

/// <summary>A word in the list of what the clue points to: from the word table, with a bar for how well it fits, or
/// from Claude, with its reason. One Claude picked that has since been marked fades, and says what it turned out to be.</summary>
internal sealed class FitRow
{
    private static readonly Brush Faint = Palette.HighlightTint(0x80);

    public FitRow(Guess guess, bool pick)
        : this(guess.Rank, guess.Word, guess.Strength switch
        {
            WordLink.Strength.Strong => "Strong",
            WordLink.Strength.Likely => "Likely",
            WordLink.Strength.Weak => "Weak",
            _ => "Long shot",
        }, "", Math.Clamp(guess.Similarity, 0.02, 1) * 240, pick, faded: false)
    {
    }

    public FitRow(int rank, string word, string strength, string reason, double bar, bool pick, bool faded)
    {
        Rank = rank.ToString();
        Word = word;
        Strength = strength;
        Reason = reason;
        ReasonVisible = reason.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        BarWidth = bar;
        BarVisible = bar > 0 ? Visibility.Visible : Visibility.Collapsed;
        BarOpacity = pick ? 1 : 0.45;
        RankBrush = pick ? Palette.Highlight : Faint;
        Opacity = faded ? 0.5 : 1;
    }

    public string Rank { get; }
    public string Word { get; }
    public string Strength { get; }
    public string Reason { get; }
    public Visibility ReasonVisible { get; }
    public double BarWidth { get; }
    public Visibility BarVisible { get; }
    public double BarOpacity { get; }
    public Brush RankBrush { get; }
    public double Opacity { get; }
}
