using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WordLink;

/// <summary>A tile of the guesser's board: its word ("" while it's empty), and what it turned out to be once it was
/// picked: blue, red, white (neutral) or black, or null while nobody knows.</summary>
public sealed class GuessTile(string text = "", Colour? mark = null)
{
    public string Text { get; set; } = text;
    public Colour? Mark { get; set; } = mark;
    public bool IsEmpty => Text.Length == 0;
}

/// <summary>
/// The board as the guessers see it: 25 words in a 5 by 5 grid, none of them coloured until it's picked. Marking what
/// each turned out to be leaves the ones still in play, and those are what a clue is matched against.
/// </summary>
public sealed class GuessBoard
{
    public const int Size = 25;

    public GuessTile[] Tiles { get; } = Enumerable.Range(0, Size).Select(_ => new GuessTile()).ToArray();

    public int WordCount => Tiles.Count(t => !t.IsEmpty);

    /// <summary>Puts what was typed or pasted into the empty tiles, in order, split as the board's boxes split it.
    /// Words already on the board are left out, and so are words beyond the 25th. Returns how many went in and how
    /// many didn't fit.</summary>
    public (int Added, int LeftOut) Add(string typed)
    {
        int added = 0, leftOut = 0;
        foreach (var text in Board.Split(typed))
        {
            var key = ClueRules.Normalize(text);
            if (key.Length == 0 || Tiles.Any(t => !t.IsEmpty && ClueRules.Normalize(t.Text) == key)) continue;
            if (Tiles.FirstOrDefault(t => t.IsEmpty) is { } tile)
            {
                tile.Text = Board.Tidy(text);
                tile.Mark = null;
                added++;
            }
            else leftOut++;
        }
        return (added, leftOut);
    }

    /// <summary>Takes a tile's word off; the tile stays, empty, for the next word typed.</summary>
    public void Remove(int tile)
    {
        Tiles[tile].Text = "";
        Tiles[tile].Mark = null;
    }

    /// <summary>What a click makes a tile: blue, red, white, black, then not marked again.</summary>
    public static Colour? Next(Colour? mark) => mark switch
    {
        null => Colour.Blue,
        Colour.Blue => Colour.Red,
        Colour.Red => Colour.Neutral,
        Colour.Neutral => Colour.Black,
        _ => null,
    };

    /// <summary>Every tile empty, for the next game.</summary>
    public void NewGame()
    {
        foreach (var tile in Tiles)
        {
            tile.Text = "";
            tile.Mark = null;
        }
    }

    public string ToJson() => JsonSerializer.Serialize(new Saved(Tiles.Select(t => new SavedTile(t.Text, t.Mark)).ToList()), GuessJson.Default.Saved);

    public static GuessBoard FromJson(string json)
    {
        var saved = JsonSerializer.Deserialize(json, GuessJson.Default.Saved) ?? throw new JsonException("Empty.");
        var board = new GuessBoard();
        for (var i = 0; i < Size && i < saved.Tiles.Count; i++)
        {
            var text = saved.Tiles[i].Text?.Trim() ?? "";
            board.Tiles[i].Text = text.Length == 0 ? "" : Board.Tidy(text);
            board.Tiles[i].Mark = text.Length == 0 ? null : saved.Tiles[i].Mark;
        }
        return board;
    }

    internal sealed record SavedTile(string? Text, Colour? Mark);

    internal sealed record Saved(List<SavedTile> Tiles);

    /// <summary>The sample board's 25 words, as guessers would see them, with three already picked: for the sample
    /// and the README's pictures.</summary>
    public static GuessBoard Sample()
    {
        var board = new GuessBoard();
        board.Add("""
            TIGER, OCEAN, CLOCK, LEMON, PIANO,
            WAVE, CASTLE, ENGINE, FORK, DRAGON,
            HONEY, PILOT, ANCHOR, MIRROR, ROCKET,
            CIRCUS, LIBRARY, PEPPER, GARDEN, PAPER,
            CANYON, SHADOW, ORCHESTRA, WINTER, BRIDGE
            """);
        board.Tiles[1].Mark = Colour.Red;
        board.Tiles[5].Mark = Colour.Blue;
        board.Tiles[19].Mark = Colour.Neutral;
        return board;
    }
}

[JsonSourceGenerationOptions(WriteIndented = true, UseStringEnumConverter = true, PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(GuessBoard.Saved))]
internal sealed partial class GuessJson : JsonSerializerContext;
