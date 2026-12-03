using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace Strongthium.WordLink.App;

/// <summary>The four card colours, the same in light and dark. Each has its full colour (Solid), a tint for a word's
/// background (Fill) and a stronger one for its edge (Edge). The black word is solid black with a grey edge, and white
/// text (the Chip style's trigger), so that it shows in both themes.</summary>
internal static class Palette
{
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
