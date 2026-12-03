using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WordLink;

/// <summary>A word Claude would pick for the clue, as it is on the board, and why, in a few words.</summary>
public sealed record ClaudePick(string Word, string Reason);

/// <summary>Claude's guesses for a clue and its number (0 when none was given): the words to pick, best first, and a
/// line on how far to go.</summary>
public sealed record ClaudeGuess(string Clue, int Number, IReadOnlyList<ClaudePick> Picks, string Advice);

/// <summary>
/// The guessers' side of Ask Claude: the words still in play, what was already picked, and the clue with its number go
/// to Claude, with the user's own API key, and the words it would pick come back, best first, each with a reason.
/// Nothing else is sent, and only when Ask Claude is pressed.
/// </summary>
public sealed class ClaudeGuesser(string apiKey, HttpClient? http = null)
{
    private readonly HttpClient http = http ?? ClaudeClueGiver.SharedHttp;

    internal const string Instructions =
        "You are a guesser in a word-association party game played by two teams, red and blue. The board has 25 words: " +
        "each team's, neutral ones, and one black word that loses the game at once for whoever picks it. Only the " +
        "clue-givers know which word is which. Your clue-giver has given a one-word clue and usually a number: how many " +
        "of your team's words it points to.\n\n" +
        "Pick the words the clue points to, as a strong player would: think about what the clue-giver meant, and why " +
        "they chose this word rather than another, which may say what they were steering clear of. Words already picked " +
        "are off the board, but their colours show what earlier clues led to.\n\n" +
        "List words still in play only, exactly as written, best first: as many as the number, then at most two more " +
        "that could also fit; with no number, up to five. Give each a short reason, a dozen words at most. In " +
        "\"advice\", say in one short sentence how far to go, and which word, if any, is a risk.";

    internal const string Schema = """
        {"type": "object", "additionalProperties": false, "required": ["picks", "advice"], "properties": {
          "picks": {"type": "array", "items": {"type": "object", "additionalProperties": false, "required": ["word", "reason"],
            "properties": {"word": {"type": "string"}, "reason": {"type": "string"}}}},
          "advice": {"type": "string"}}}
        """;

    /// <summary>Claude's picks for the board's clue and number; they're checked against the words still in play.</summary>
    public async Task<ClaudeGuess> GuessAsync(GuessBoard board, CancellationToken cancel = default)
    {
        var answer = await ClaudeClueGiver.SendAsync(http, apiKey, ClaudeClueGiver.Body(Instructions, Schema, json => json.WriteString("content", Ask(board))), cancel);
        return Check(answer, board);
    }

    internal static string Ask(GuessBoard board)
    {
        string Picked(Colour colour) => string.Join(", ", board.Tiles.Where(t => !t.IsEmpty && t.Mark == colour).Select(t => t.Text));
        var open = board.Tiles.Where(t => !t.IsEmpty && t.Mark is null).Select(t => t.Text);
        var picked = new[] { (Colour.Blue, "blue"), (Colour.Red, "red"), (Colour.Neutral, "neutral"), (Colour.Black, "black") }
            .Select(c => (Name: c.Item2, Words: Picked(c.Item1))).Where(c => c.Words.Length > 0)
            .Select(c => $"  {c.Name}: {c.Words}").ToList();
        return $"The clue: {board.Clue.Trim()}" + (board.Number > 0 ? $", for {board.Number}" : ", with no number") + "\n\n"
            + $"Words still in play: {string.Join(", ", open)}\n"
            + (picked.Count > 0 ? "Already picked, by colour:\n" + string.Join("\n", picked) + "\n" : "Nothing has been picked yet.\n");
    }

    /// <summary>Claude's answer, with each pick matched to a word still in play; a word that isn't one is left out.</summary>
    internal static ClaudeGuess Check(string json, GuessBoard board)
    {
        Reply? answer;
        try
        {
            answer = JsonSerializer.Deserialize(json, GuesserJson.Default.Reply);
        }
        catch (JsonException e)
        {
            throw new ClaudeException("Claude's answer couldn't be read; try again.", e);
        }
        if (answer is null) throw new ClaudeException("Claude didn't answer; try again.");
        var open = board.Tiles.Where(t => !t.IsEmpty && t.Mark is null).ToDictionary(t => ClueRules.Normalize(t.Text), t => t.Text);
        var picks = new List<ClaudePick>();
        foreach (var pick in answer.Picks ?? [])
            if (open.TryGetValue(ClueRules.Normalize(pick?.Word ?? ""), out var word) && picks.All(p => p.Word != word))
                picks.Add(new ClaudePick(word, pick!.Reason?.Trim() ?? ""));
        if (picks.Count == 0) throw new ClaudeException("Claude picked no word that's still on the board; ask again.");
        return new ClaudeGuess(board.Clue.Trim(), board.Number, picks, answer.Advice?.Trim() ?? "");
    }

    internal sealed record Pick(string? Word, string? Reason);

    internal sealed record Reply(List<Pick?>? Picks, string? Advice);
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(ClaudeGuesser.Reply))]
internal sealed partial class GuesserJson : JsonSerializerContext;
