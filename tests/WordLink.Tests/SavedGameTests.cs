namespace Strongthium.WordLink.Tests;

/// <summary>A game comes back as it was left: the clues found and Claude's answer with the board, and the clue typed with
/// the guess grid.</summary>
public sealed class SavedGameTests
{
    [Fact]
    public void TheBoardKeepsItsFoundCluesAndClaudesAnswer()
    {
        var board = Board.Sample();
        board.CluesShown = true;
        board.ClaudeAnswer = new ClaudeClue("lighthouse", 2, ["OCEAN", "SHADOW"], "It stands by the ocean.");
        var copy = Board.FromJson(board.ToJson());
        Assert.True(copy.CluesShown);
        Assert.Equal("lighthouse", copy.ClaudeAnswer!.Clue);
        Assert.Equal(["OCEAN", "SHADOW"], copy.ClaudeAnswer.Links);
        Assert.Equal("It stands by the ocean.", copy.ClaudeAnswer.Reason);
    }

    [Fact]
    public void ABoardSavedBeforeThisHasNeither()
    {
        var old = Board.FromJson("""{ "words": [ { "text": "OCEAN", "colour": "Red", "guessed": false } ], "team": "Blue", "boldness": "Bold" }""");
        Assert.False(old.CluesShown);
        Assert.Null(old.ClaudeAnswer);
        Assert.Equal(Colour.Blue, old.Team);
    }

    [Fact]
    public void ANewGameForgetsThem()
    {
        var board = Board.Sample();
        board.CluesShown = true;
        board.ClaudeAnswer = new ClaudeClue("lighthouse", 2, [], "");
        board.NewGame();
        Assert.False(board.CluesShown);
        Assert.Null(board.ClaudeAnswer);
    }

    [Fact]
    public void TheGuessGridKeepsItsClueAndNumber()
    {
        var grid = GuessBoard.Sample();
        grid.Clue = "music";
        grid.Number = 2;
        var copy = GuessBoard.FromJson(grid.ToJson());
        Assert.Equal(("music", 2), (copy.Clue, copy.Number));

        copy.NewGame();
        Assert.Equal(("", 0), (copy.Clue, copy.Number));
        Assert.Equal(("", 0), (GuessBoard.FromJson("""{ "tiles": [], "number": 42 }""").Clue, GuessBoard.FromJson("""{ "tiles": [], "number": 42 }""").Number));
    }
}
