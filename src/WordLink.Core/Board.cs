using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WordLink;

/// <summary>The four kinds of card: each team's, the neutral ones, and the one that loses the game.</summary>
public enum Colour { Red, Blue, Neutral, Black }

/// <summary>How close a call a clue may be: Careful wants a wide gap between your words and the rest.</summary>
public enum Boldness { Careful, Normal, Bold }

/// <summary>A word on the board, and whether it has been guessed (then it counts for nothing either way).</summary>
public sealed class BoardWord(string text, Colour colour, bool guessed = false)
{
    public string Text { get; } = text;
    public Colour Colour { get; } = colour;
    public bool Guessed { get; set; } = guessed;
}

/// <summary>The board's words, by colour, and the choices last made, as they're saved between runs.</summary>
public sealed class Board
{
    public List<BoardWord> Words { get; init; } = [];
    public Colour Team { get; set; } = Colour.Red;
    public Boldness Boldness { get; set; } = Boldness.Normal;

    /// <summary>Whether the clues were found for the board as it is, and Claude's last clue for it, so that they come back
    /// with the board. Any change to the board, the team or the boldness clears both.</summary>
    public bool CluesShown { get; set; }

    public ClaudeClue? ClaudeAnswer { get; set; }

    public IEnumerable<BoardWord> Of(Colour colour) => Words.Where(w => w.Colour == colour);

    public IEnumerable<BoardWord> Open => Words.Where(w => !w.Guessed);

    /// <summary>Adds what was typed or pasted: words separated by commas, semicolons, tabs or new lines; a line with
    /// no separators but spaces is taken as several words unless it's two short words (one card like "ice cream" is
    /// typed on its own line). Words already on the board are left out. Returns the words added.</summary>
    public List<BoardWord> Add(Colour colour, string typed)
    {
        var added = new List<BoardWord>();
        foreach (var text in Split(typed))
        {
            var key = ClueRules.Normalize(text);
            if (key.Length == 0 || Words.Any(w => ClueRules.Normalize(w.Text) == key)) continue;
            var word = new BoardWord(Tidy(text), colour);
            Words.Add(word);
            added.Add(word);
        }
        return added;
    }

    internal static IEnumerable<string> Split(string typed)
    {
        var pieces = typed.Split([',', ';', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (pieces.Length == 1 && pieces[0].Split(' ', StringSplitOptions.RemoveEmptyEntries) is { Length: > 2 } spaced)
            return spaced;
        return pieces;
    }

    internal static string Tidy(string text) => string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();

    public void NewGame()
    {
        Words.Clear();
        CluesShown = false;
        ClaudeAnswer = null;
    }

    public string ToJson() => JsonSerializer.Serialize(new Saved(Words.Select(w => new SavedWord(w.Text, w.Colour, w.Guessed)).ToList(), Team, Boldness, CluesShown,
        ClaudeAnswer is { } a ? new SavedClaude(a.Clue, a.Number, [.. a.Links], a.Reason) : null), BoardJson.Default.Saved);

    public static Board FromJson(string json)
    {
        var saved = JsonSerializer.Deserialize(json, BoardJson.Default.Saved) ?? throw new JsonException("Empty.");
        return new Board
        {
            Words = saved.Words.Where(w => !string.IsNullOrWhiteSpace(w.Text)).Select(w => new BoardWord(w.Text, w.Colour, w.Guessed)).ToList(),
            Team = saved.Team is Colour.Red or Colour.Blue ? saved.Team : Colour.Red,
            Boldness = saved.Boldness,
            CluesShown = saved.CluesShown,
            ClaudeAnswer = saved.Claude is { Clue.Length: > 0 } c ? new ClaudeClue(c.Clue, c.Number, c.Links ?? [], c.Reason ?? "") : null,
        };
    }

    internal sealed record SavedWord(string Text, Colour Colour, bool Guessed);

    internal sealed record SavedClaude(string Clue, int Number, List<string>? Links, string? Reason);

    internal sealed record Saved(List<SavedWord> Words, Colour Team, Boldness Boldness, bool CluesShown = false, SavedClaude? Claude = null);

    /// <summary>A made-up board, for the sample and the README's pictures.</summary>
    public static Board Sample()
    {
        var board = new Board();
        board.Add(Colour.Red, "OCEAN, PIANO, ROCKET, HONEY, CASTLE, SHADOW, BRIDGE, PEPPER, LIBRARY");
        board.Add(Colour.Blue, "WAVE, ORCHESTRA, ENGINE, GARDEN, DRAGON, MIRROR, CANYON, LEMON");
        board.Add(Colour.Neutral, "FORK, PILOT, WINTER, CIRCUS, PAPER, TIGER, CLOCK");
        board.Add(Colour.Black, "ANCHOR");
        return board;
    }
}

[JsonSourceGenerationOptions(WriteIndented = true, UseStringEnumConverter = true, PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(Board.Saved))]
internal sealed partial class BoardJson : JsonSerializerContext;
