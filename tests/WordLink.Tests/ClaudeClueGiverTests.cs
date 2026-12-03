using System.Net;
using System.Text.Json;

namespace Strongthium.WordLink.Tests;

/// <summary>What's sent to Claude and how its answers are read; nothing here goes over the network.</summary>
public sealed class ClaudeClueGiverTests
{
    [Fact]
    public void AsksForTheTeamsUnguessedWordsByColour()
    {
        var board = Board.Sample();
        board.Words.Single(w => w.Text == "LEMON").Guessed = true;
        var ask = ClaudeClueGiver.Ask(board, Colour.Blue, Boldness.Careful);
        Assert.Contains("clue for blue", ask);
        Assert.Contains("Your words: WAVE, ORCHESTRA, ENGINE, GARDEN, DRAGON, MIRROR, CANYON\n", ask);
        Assert.Contains("The other team's words: OCEAN, PIANO", ask);
        Assert.Contains("The black word: ANCHOR", ask);
        Assert.Contains("Already guessed (no longer on the board, and the clue may be one of them): LEMON", ask);
        Assert.Contains("Play it safe", ask);
    }

    [Fact]
    public void TheRequestHasTheModelSchemaAndFallbacks()
    {
        using var request = JsonDocument.Parse(ClaudeClueGiver.Request("Your words: OCEAN"));
        var root = request.RootElement;
        Assert.Equal("claude-opus-5-5", root.GetProperty("model").GetString());
        Assert.Equal("default", root.GetProperty("fallbacks").GetString());
        Assert.Equal("json_schema", root.GetProperty("output_config").GetProperty("format").GetProperty("type").GetString());
        Assert.Equal("Your words: OCEAN", root.GetProperty("messages")[0].GetProperty("content").GetString());
    }

    [Fact]
    public void ReadsAClueAndMatchesItsLinksToTheBoard()
    {
        var clue = ClaudeClueGiver.Check("""{"clue": "Ferry", "number": 2, "links": ["ocean", "Bridge", "WAVE"], "reason": "A ferry crosses."}""", Board.Sample(), Colour.Red);
        Assert.Equal("ferry", clue.Clue);
        Assert.Equal(["OCEAN", "BRIDGE"], clue.Links);
        Assert.Equal(2, clue.Number);
        Assert.Equal("A ferry crosses.", clue.Reason);
    }

    [Fact]
    public void RefusesAClueThatBreaksTheRules()
    {
        var problem = Assert.Throws<ClaudeException>(() =>
            ClaudeClueGiver.Check("""{"clue": "oceans", "number": 1, "links": ["OCEAN"], "reason": ""}""", Board.Sample(), Colour.Red));
        Assert.Contains("OCEAN", problem.Message);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{"clue": "", "number": 0, "links": [], "reason": ""}""")]
    public void SaysWhenTheAnswerIsNoGood(string json) =>
        Assert.Throws<ClaudeException>(() => ClaudeClueGiver.Check(json, Board.Sample(), Colour.Red));

    [Fact]
    public void ReadsTheAnswerText() =>
        Assert.Equal("{\"clue\":\"ferry\"}", ClaudeClueGiver.Answer(HttpStatusCode.OK,
            """{"stop_reason": "end_turn", "content": [{"type": "thinking", "thinking": ""}, {"type": "text", "text": "{\"clue\":\"ferry\"}"}]}"""));

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "{\"error\": {\"message\": \"invalid x-api-key\"}}", "wasn't accepted")]
    [InlineData((HttpStatusCode)529, "{\"error\": {\"message\": \"Overloaded\"}}", "busy")]
    [InlineData(HttpStatusCode.BadRequest, "{\"error\": {\"message\": \"bad thing\"}}", "bad thing")]
    [InlineData(HttpStatusCode.OK, "{\"stop_reason\": \"refusal\", \"content\": []}", "declined")]
    [InlineData(HttpStatusCode.OK, "<html>", "unreadable")]
    public void ExplainsWhyThereIsNoAnswer(HttpStatusCode status, string body, string expected) =>
        Assert.Contains(expected, Assert.Throws<ClaudeException>(() => ClaudeClueGiver.Answer(status, body)).Message);
}
