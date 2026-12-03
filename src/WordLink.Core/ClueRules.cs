using System.Text;

namespace Strongthium.WordLink;

/// <summary>
/// What a clue may be: one word, and not a word on the board, nor a form of one ("runs" for RUN), nor a part of one or
/// one it's part of ("sea" for SEAHORSE, "horses" for HORSE). Stricter than the usual table rules, so that a clue it
/// gives is never one the other side can object to.
/// </summary>
public static class ClueRules
{
    /// <summary>A board word or clue as it's compared: lower case, letters only, words separated by one space.</summary>
    public static string Normalize(string text)
    {
        var builder = new StringBuilder(text.Length);
        var space = false;
        foreach (var c in text.Trim().ToLowerInvariant())
        {
            if (c is >= 'a' and <= 'z')
            {
                if (space && builder.Length > 0) builder.Append(' ');
                space = false;
                builder.Append(c);
            }
            else if (c is ' ' or '-' or '_') space = true;
        }
        return builder.ToString();
    }

    /// <summary>The word without the usual English endings, for comparing forms of a word.</summary>
    public static string Stem(string word)
    {
        foreach (var (ending, put) in Endings)
            if (word.Length - ending.Length >= 3 && word.EndsWith(ending, StringComparison.Ordinal))
                return word[..^ending.Length] + put;
        return word;
    }

    private static readonly (string Ending, string Put)[] Endings =
    [
        ("ies", "y"), ("ings", ""), ("ing", ""), ("ers", ""), ("er", ""), ("ed", ""), ("es", ""), ("ly", ""), ("s", ""),
    ];

    /// <summary>Whether the clue may be given with these words on the board (normalized or not).</summary>
    public static bool Allowed(string clue, IEnumerable<string> board) => Conflict(clue, board) is null;

    /// <summary>The board word the clue is too close to in spelling, or null if there's none.</summary>
    public static string? Conflict(string clue, IEnumerable<string> board)
    {
        var c = Normalize(clue);
        if (c.Length == 0 || c.Contains(' ')) return clue;
        foreach (var text in board)
        {
            var whole = Normalize(text);
            foreach (var w in whole.Split(' ', StringSplitOptions.RemoveEmptyEntries).Append(whole.Replace(" ", "")))
                if (Clash(c, w)) return text;
        }
        return null;
    }

    private static bool Clash(string clue, string word)
    {
        if (word.Length == 0) return false;
        if (clue == word || Stem(clue) == Stem(word)) return true;
        // A part of the word, or the word a part of the clue, also in the singular ("horses" for SEAHORSE).
        return Contains(clue, word) || (clue.Length >= 4 && clue.EndsWith('s') && Contains(clue[..^1], word));
    }

    private static bool Contains(string clue, string word)
    {
        var (shorter, longer) = clue.Length <= word.Length ? (clue, word) : (word, clue);
        return shorter.Length >= 3 && (longer.StartsWith(shorter, StringComparison.Ordinal) || longer.EndsWith(shorter, StringComparison.Ordinal));
    }
}
