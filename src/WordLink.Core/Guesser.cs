namespace Strongthium.WordLink;

/// <summary>How well a word fits a clue, from what the word table says.</summary>
public enum Strength { Strong, Likely, Weak, Unlikely }

/// <summary>A tile still in play, and how well its word fits the clue: <paramref name="Rank"/> 1 is the best fit.</summary>
public sealed record Guess(int Tile, string Word, float Similarity, Strength Strength, int Rank);

/// <summary>Every tile still in play, best fit first; the words it doesn't know; and what stopped it, if anything.</summary>
public sealed record GuessSearch(IReadOnlyList<Guess> Guesses, IReadOnlyList<string> Unknown, string? Problem);

/// <summary>
/// The other side of the game: given the clue, which of the words not yet picked it points to. Each is scored by how
/// alike it and the clue are in the word table (the same measure the clue finder uses), and the scores are put in
/// bands: <see cref="Strength.Strong"/> is a link most players would see, <see cref="Strength.Likely"/> a fair one,
/// <see cref="Strength.Weak"/> a stretch.
/// </summary>
public static class Guesser
{
    public const float StrongAt = 0.40f;
    public const float LikelyAt = 0.28f;
    public const float WeakAt = 0.20f;

    public static Strength StrengthOf(float similarity) =>
        similarity >= StrongAt ? Strength.Strong : similarity >= LikelyAt ? Strength.Likely : similarity >= WeakAt ? Strength.Weak : Strength.Unlikely;

    public static GuessSearch Rank(WordTable table, GuessBoard board, string clue)
    {
        var key = ClueRules.Normalize(clue);
        if (key.Length == 0) return new([], [], "Type the clue that was given.");
        if (table.Vector(key) is not { } unit) return new([], [], $"{clue.Trim()} isn't a word it knows. Check the spelling.");

        var open = Enumerable.Range(0, GuessBoard.Size).Where(i => !board.Tiles[i].IsEmpty && board.Tiles[i].Mark is null).ToList();
        if (open.Count == 0)
            return new([], [], board.WordCount == 0 ? "There are no words on the board yet." : "Every word on the board has been marked.");

        string? problem = null;
        var scored = new List<(int Tile, string Word, float Similarity)>();
        var unknown = new List<string>();
        foreach (var i in open)
        {
            var word = board.Tiles[i].Text;
            if (ClueRules.Normalize(word) == key)
            {
                problem = $"{word} is on the board itself, so it isn't a fair clue; it's left out.";
                continue;
            }
            if (table.Vector(word) is not { } vector)
            {
                unknown.Add(word);
                continue;
            }
            float similarity = 0;
            for (var d = 0; d < vector.Length; d++) similarity += vector[d] * unit[d];
            scored.Add((i, word, similarity));
        }

        var guesses = scored.OrderByDescending(s => s.Similarity)
            .Select((s, rank) => new Guess(s.Tile, s.Word, s.Similarity, StrengthOf(s.Similarity), rank + 1))
            .ToList();
        return new(guesses, unknown, problem);
    }
}
