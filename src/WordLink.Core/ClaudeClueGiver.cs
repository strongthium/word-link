using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WordLink;

/// <summary>Claude's clue: the word, how many it's for, which they are, and why, in a sentence.</summary>
public sealed record ClaudeClue(string Clue, int Number, IReadOnlyList<string> Links, string Reason);

/// <summary>Why Claude couldn't give a clue, in words for the user.</summary>
public sealed class ClaudeException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// Claude, through the Anthropic API (its HTTP Messages API, called directly) with the user's own API key: the board's
/// unguessed words by colour go to it, and a clue comes back as JSON in a set shape (structured outputs). Nothing else is
/// sent, and only when Ask Claude is pressed. Kept in step with health-reminder's KitchenAssistant.
/// </summary>
public sealed class ClaudeClueGiver(string apiKey, HttpClient? http = null)
{
    public const string Model = "claude-opus-5-5";
    private const string Endpoint = "https://api.anthropic.com/v1/messages";
    private const string ApiVersion = "2026-10-21";
    // Fallbacks: "default" lets the API choose a model to answer if a safety classifier declines.
    private const string FallbackBeta = "server-side-fallback-2026-07-01";

    internal static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromMinutes(3) };

    private readonly HttpClient http = http ?? SharedHttp;

    internal const string Instructions =
        "You are the clue-giver in a word-association party game played by two teams, red and blue. The board has each " +
        "team's words, neutral words, and one black word. You give your team a clue: a single English word and a number, " +
        "the number of your team's words it points to. Your team then guesses words one at a time: a neutral word or the " +
        "other team's word ends the turn, and the black word loses the game at once.\n\n" +
        "Find the clue that links as many of your team's words as can be done safely. A guesser hearing it must think of " +
        "those words before any other word on the board: keep well away from the black word above all, then the other " +
        "team's words, then the neutral ones. Prefer a clear link for two words over a strained one for four. Rules: the " +
        "clue is one ordinary word (a well-known name is fine); it may not be a word on the board, a form of one (plural, " +
        "past tense), part of one, or contain one; and it's about meaning, not spelling or rhymes.\n\n" +
        "In \"links\", list exactly the board words the clue is for, as written. In \"reason\", say in one short " +
        "sentence how the clue links them and which other word, if any, it risks.";

    internal const string Schema = """
        {"type": "object", "additionalProperties": false, "required": ["clue", "number", "links", "reason"], "properties": {
          "clue": {"type": "string"}, "number": {"type": "integer"},
          "links": {"type": "array", "items": {"type": "string"}}, "reason": {"type": "string"}}}
        """;

    /// <summary>A clue for the team's unguessed words. The answer is checked against the clue rules and the board.</summary>
    public async Task<ClaudeClue> ClueAsync(Board board, Colour team, Boldness boldness, CancellationToken cancel = default)
    {
        var answer = await SendAsync(http, apiKey, Request(Ask(board, team, boldness)), cancel);
        return Check(answer, board, team);
    }

    internal static string Ask(Board board, Colour team, Boldness boldness)
    {
        string List(Colour colour) => string.Join(", ", board.Open.Where(w => w.Colour == colour).Select(w => w.Text)) is { Length: > 0 } list ? list : "(none left)";
        var other = team == Colour.Red ? Colour.Blue : Colour.Red;
        var guessed = string.Join(", ", board.Words.Where(w => w.Guessed).Select(w => w.Text));
        var risk = boldness switch
        {
            Boldness.Careful => "Play it safe: a clue for fewer words is fine if no other word comes close.",
            Boldness.Bold => "Take a risk to link more words, but never one that could lead to the black word.",
            _ => "Balance linking more words against the risk.",
        };
        return $"You give the clue for {team.ToString().ToLowerInvariant()}.\n\n"
            + $"Your words: {List(team)}\nThe other team's words: {List(other)}\nNeutral words: {List(Colour.Neutral)}\nThe black word: {List(Colour.Black)}\n"
            + (guessed.Length > 0 ? $"Already guessed (no longer on the board, and the clue may be one of them): {guessed}\n" : "")
            + $"\n{risk}";
    }

    internal static ClaudeClue Check(string json, Board board, Colour team)
    {
        Reply? answer;
        try
        {
            answer = JsonSerializer.Deserialize(json, ClaudeJson.Default.Reply);
        }
        catch (JsonException e)
        {
            throw new ClaudeException("Claude's answer couldn't be read; try again.", e);
        }
        if (answer is null || string.IsNullOrWhiteSpace(answer.Clue)) throw new ClaudeException("Claude didn't give a clue; try again.");
        var clue = answer.Clue.Trim();
        if (ClueRules.Conflict(clue, board.Open.Select(w => w.Text)) is { } clash)
            throw new ClaudeException($"Claude suggested \"{clue}\", which is too close to {clash} on the board; ask again.");
        var ours = board.Open.Where(w => w.Colour == team).ToDictionary(w => ClueRules.Normalize(w.Text), w => w.Text);
        var links = answer.Links.Select(l => ours.GetValueOrDefault(ClueRules.Normalize(l))).OfType<string>().Distinct().ToList();
        return new ClaudeClue(clue.ToLowerInvariant(), Math.Max(links.Count, 1), links, answer.Reason.Trim());
    }

    /// <summary>The body of a request: Claude Opus 5.5 at medium effort, one user message, the answer in the schema's
    /// shape, and the server's own fallback models if a safety classifier declines.</summary>
    internal static string Request(string ask) => Body(Instructions, Schema, json => json.WriteString("content", ask));

    /// <summary>A request's body, with these instructions and schema; <paramref name="content"/> writes the user
    /// message's content (text, or an image and text).</summary>
    internal static string Body(string system, string schema, Action<Utf8JsonWriter> content)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartObject();
            json.WriteString("model", Model);
            json.WriteNumber("max_tokens", 16000);
            json.WriteString("fallbacks", "default");
            json.WriteString("system", system);
            json.WriteStartObject("output_config");
            json.WriteString("effort", "medium");
            json.WriteStartObject("format");
            json.WriteString("type", "json_schema");
            json.WritePropertyName("schema");
            using (var parsed = JsonDocument.Parse(schema)) parsed.RootElement.WriteTo(json);
            json.WriteEndObject();
            json.WriteEndObject();
            json.WriteStartArray("messages");
            json.WriteStartObject();
            json.WriteString("role", "user");
            content(json);
            json.WriteEndObject();
            json.WriteEndArray();
            json.WriteEndObject();
        }
        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    /// <summary>Sends the request; the JSON text of the answer, or why there isn't one, in plain words.</summary>
    internal static async Task<string> SendAsync(HttpClient http, string apiKey, string body, CancellationToken cancel)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("anthropic-version", ApiVersion);
        request.Headers.Add("anthropic-beta", FallbackBeta);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        HttpResponseMessage response;
        string text;
        try
        {
            response = await http.SendAsync(request, cancel);
            text = await response.Content.ReadAsStringAsync(cancel);
        }
        catch (HttpRequestException e)
        {
            throw new ClaudeException("Couldn't reach Anthropic: check the internet connection.", e);
        }
        catch (TaskCanceledException e) when (!cancel.IsCancellationRequested)
        {
            throw new ClaudeException("Anthropic took too long to answer; try again.", e);
        }
        using (response)
            return Answer(response.StatusCode, text);
    }

    /// <summary>The JSON text of an answer, from the response's status and body.</summary>
    internal static string Answer(HttpStatusCode status, string body)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException e)
        {
            throw new ClaudeException($"Anthropic answered with something unreadable (HTTP {(int)status}).", e);
        }
        using (document)
        {
            var root = document.RootElement;
            if (status != HttpStatusCode.OK)
            {
                var message = root.TryGetProperty("error", out var error) && error.TryGetProperty("message", out var m) ? m.GetString() : null;
                throw (int)status switch
                {
                    401 or 403 => new ClaudeException("The Anthropic API key wasn't accepted: check it in Settings."),
                    429 or 529 => new ClaudeException("Anthropic is busy, or the key's limit is reached: try again in a minute."),
                    >= 500 => new ClaudeException("Anthropic had a problem answering; try again in a minute."),
                    _ => new ClaudeException("Anthropic couldn't answer: " + (message ?? $"HTTP {(int)status}")),
                };
            }
            if (root.TryGetProperty("stop_reason", out var stop) && stop.GetString() == "refusal")
                throw new ClaudeException("Claude declined to answer this one.");
            var answer = new StringBuilder();
            if (root.TryGetProperty("content", out var content))
                foreach (var block in content.EnumerateArray())
                    if (block.TryGetProperty("type", out var type) && type.GetString() == "text" && block.TryGetProperty("text", out var t))
                        answer.Append(t.GetString());
            if (answer.Length == 0) throw new ClaudeException("Claude didn't answer; try again.");
            return answer.ToString();
        }
    }

    internal sealed record Reply(string Clue, int Number, List<string> Links, string Reason);
}

/// <summary>Reads the answers without reflection (the library is trimmable).</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(ClaudeClueGiver.Reply))]
internal sealed partial class ClaudeJson : JsonSerializerContext;
