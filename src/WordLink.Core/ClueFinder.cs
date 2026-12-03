namespace Strongthium.WordLink;

/// <summary>A suggested clue: the word, how many of the team's words it's meant for, which they are, and the word of
/// any other colour that it's closest to, so the clue-giver can judge the risk.</summary>
public sealed record Clue(string Word, int Count, IReadOnlyList<string> Links, string Nearest, Colour NearestColour, double Gap, bool NearBlack);

/// <summary>What a search found: the clues, best first, the board words the table doesn't know (left out), and, when
/// there are no clues, why.</summary>
public sealed record ClueSearch(IReadOnlyList<Clue> Clues, IReadOnlyList<string> Unknown, string? Problem);

/// <summary>
/// Finds clues from the word table. Every word that may be suggested is compared with every unguessed board word. For
/// it to be given for <c>n</c> of the team's words, the <c>n</c> it's closest to must all be closer to it than every
/// other word on the board is, by a margin that depends on that word's colour and on the boldness: widest for the
/// black word, then the other team's, then the neutral ones. It must also be at least somewhat related to each of them.
/// Clues for more words rank higher; among the same count, the one with more room to spare.
/// </summary>
public static class ClueFinder
{
    /// <summary>The margins (in cosine similarity) and the least likeness a link must have, by boldness.</summary>
    internal sealed record Margins(float Neutral, float Opponent, float Black, float Floor);

    internal static Margins For(Boldness boldness) => boldness switch
    {
        Boldness.Careful => new(0.08f, 0.12f, 0.22f, 0.40f),
        Boldness.Bold => new(0.00f, 0.03f, 0.10f, 0.28f),
        _ => new(0.04f, 0.07f, 0.15f, 0.33f),
    };

    /// <summary>The most words one clue is offered for: past that, the links get thin.</summary>
    internal const int MostLinks = 4;

    public static ClueSearch Find(WordTable table, Board board, Colour team, Boldness boldness, int howMany = 5)
    {
        var margins = For(boldness);
        var unknown = new List<string>();
        var ours = new List<(string Text, float[] Vector)>();
        var others = new List<(string Text, Colour Colour, float[] Vector, float Margin)>();
        foreach (var word in board.Open)
        {
            if (table.Vector(word.Text) is not { } vector)
            {
                unknown.Add(word.Text);
                continue;
            }
            if (word.Colour == team) ours.Add((word.Text, vector));
            else others.Add((word.Text, word.Colour, vector, word.Colour switch
            {
                Colour.Black => margins.Black,
                Colour.Neutral => margins.Neutral,
                _ => margins.Opponent,
            }));
        }
        var teamName = team.ToString().ToLowerInvariant();
        if (!board.Open.Any(w => w.Colour == team)) return new([], unknown, $"There are no unguessed {teamName} words.");
        if (ours.Count == 0) return new([], unknown, $"None of the {teamName} words are in the word table.");

        var boardTexts = board.Open.Select(w => w.Text).ToList();
        var found = new List<(Clue Clue, double Score)>();
        var mine = new float[ours.Count];
        var order = new int[ours.Count];
        var keys = new float[ours.Count];
        foreach (var candidate in table.Candidates)
        {
            // The danger line: the closest any other word comes, plus its margin.
            var danger = float.MinValue;
            var nearest = -1;
            float nearestSimilarity = float.MinValue;
            for (var o = 0; o < others.Count; o++)
            {
                var similarity = table.Similarity(candidate, others[o].Vector);
                if (similarity + others[o].Margin > danger) danger = similarity + others[o].Margin;
                if (similarity > nearestSimilarity)
                {
                    nearestSimilarity = similarity;
                    nearest = o;
                }
            }
            for (var t = 0; t < ours.Count; t++)
            {
                mine[t] = table.Similarity(candidate, ours[t].Vector);
                keys[t] = -mine[t];
                order[t] = t;
            }
            Array.Sort(keys, order);

            // The most words it can safely be given for.
            var count = 0;
            for (var n = 1; n <= Math.Min(ours.Count, MostLinks); n++)
            {
                var weakest = mine[order[n - 1]];
                if (weakest < margins.Floor || weakest <= danger) break;
                count = n;
            }
            if (count == 0) continue;
            var word = table.Word(candidate);
            if (!ClueRules.Allowed(word, boardTexts)) continue;

            var weakestLink = mine[order[count - 1]];
            var gap = weakestLink - Math.Max(danger, margins.Floor);
            // Each word linked counts for more than any gap can (gaps are 0..0.6 or so), but a wide one breaks a tie.
            var score = count + 1.0 * gap + 0.5 * (weakestLink - margins.Floor);
            var links = order.Take(count).Select(t => ours[t].Text).ToList();
            var black = others.Where(o => o.Colour == Colour.Black).Select(o => table.Similarity(candidate, o.Vector)).DefaultIfEmpty(float.MinValue).Max();
            var nearBlack = black > weakestLink - 0.12f;
            found.Add((new Clue(word, count, links, nearest >= 0 ? others[nearest].Text : "", nearest >= 0 ? others[nearest].Colour : Colour.Neutral,
                gap, nearBlack), score));
        }

        // Best first; a clue for the same words as a better one (a near twin) is left out.
        var clues = new List<Clue>();
        var seen = new Dictionary<string, int>();
        foreach (var (clue, _) in found.OrderByDescending(f => f.Score))
        {
            var key = string.Join('|', clue.Links.Order());
            if (seen.TryGetValue(key, out var times) && times >= 1) continue;
            if (clues.Any(c => ClueRules.Stem(c.Word) == ClueRules.Stem(clue.Word))) continue;
            seen[key] = times + 1;
            clues.Add(clue);
            if (clues.Count == howMany) break;
        }
        return new(clues, unknown, clues.Count > 0 ? null
            : boldness == Boldness.Bold ? "No clue keeps clear of the other words. Mark guessed words, or check the spelling."
            : "No clue keeps clear of the other words at this boldness. Try Bold.");
    }
}
