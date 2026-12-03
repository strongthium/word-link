using System.Text.Json;

namespace Strongthium.WordLink.Tests;

/// <summary>What's sent to Claude for a guess, and how its answer is read; nothing here goes over the network.</summary>
public sealed class ClaudeGuesserTests
{
    private static GuessBoard Board(string clue = "music", int number = 2)
    {
        var board = GuessBoard.Sample();
        board.Clue = clue;
        board.Number = number;
        return board;
    }

    [Fact]
    public void AsksWithTheClueTheWordsInPlayAndWhatWasPicked()
    {
        var ask = ClaudeGuesser.Ask(Board());
        Assert.StartsWith("The clue: music, for 2\n", ask);
        Assert.Contains("Words still in play: TIGER, CLOCK, LEMON, PIANO, CASTLE", ask);
        Assert.DoesNotContain("in play: TIGER, OCEAN", ask);
        Assert.Contains("  blue: WAVE\n  red: OCEAN\n  neutral: PAPER\n", ask);
        Assert.Contains(", with no number", ClaudeGuesser.Ask(Board(number: 0)));
    }

    [Fact]
    public void TheRequestHasTheGuessersSchema()
    {
        var body = ClaudeClueGiver.Body(ClaudeGuesser.Instructions, ClaudeGuesser.Schema, json => json.WriteString("content", "x"));
        using var request = JsonDocument.Parse(body);
        var schema = request.RootElement.GetProperty("output_config").GetProperty("format").GetProperty("schema");
        Assert.Equal(["picks", "advice"], schema.GetProperty("required").EnumerateArray().Select(e => e.GetString()));
        Assert.Contains("guesser", request.RootElement.GetProperty("system").GetString());
    }

    [Fact]
    public void ReadsThePicksAndMatchesThemToTheWordsInPlay()
    {
        var guess = ClaudeGuesser.Check("""
            {"picks": [{"word": "orchestra", "reason": "It plays music."}, {"word": "Piano", "reason": "An instrument."},
                       {"word": "OCEAN", "reason": "Already picked."}, {"word": "GUITAR", "reason": "Not on the board."},
                       {"word": "PIANO", "reason": "Twice."}, {"word": "CIRCUS", "reason": " Has a band. "}],
             "advice": "Stop after two."}
            """, Board());
        Assert.Equal([new ClaudePick("ORCHESTRA", "It plays music."), new ClaudePick("PIANO", "An instrument."), new ClaudePick("CIRCUS", "Has a band.")], guess.Picks);
        Assert.Equal(("music", 2, "Stop after two."), (guess.Clue, guess.Number, guess.Advice));
    }

    [Theory]
    [InlineData("""{"picks": [{"word": "GUITAR", "reason": ""}], "advice": ""}""", "no word that's still on the board")]
    [InlineData("""{"picks": [], "advice": ""}""", "no word that's still on the board")]
    [InlineData("not json", "couldn't be read")]
    public void SaysWhenTheAnswerIsNoGood(string json, string expected) =>
        Assert.Contains(expected, Assert.Throws<ClaudeException>(() => ClaudeGuesser.Check(json, Board())).Message);

    [Fact]
    public void ThePicksAreKeptWithTheGameWhileTheyAnswerTheClue()
    {
        var board = Board();
        board.ClaudeAnswer = new ClaudeGuess("music", 2, [new("ORCHESTRA", "It plays music.")], "Stop after one.");
        Assert.True(board.ClaudeAnswersClue);

        var copy = GuessBoard.FromJson(board.ToJson());
        Assert.True(copy.ClaudeAnswersClue);
        Assert.Equal("It plays music.", copy.ClaudeAnswer!.Picks[0].Reason);

        copy.Tiles[0].Mark = Colour.Blue;
        Assert.True(copy.ClaudeAnswersClue);
        copy.Number = 3;
        Assert.False(copy.ClaudeAnswersClue);

        board.Remove(0);
        Assert.Null(board.ClaudeAnswer);
    }
}
