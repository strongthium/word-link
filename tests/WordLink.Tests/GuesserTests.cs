namespace Strongthium.WordLink.Tests;

public sealed class GuesserTests
{
    // Three directions: fruit, vehicles and furniture; "fruit" points at the first, "drive" between vehicles and a little fruit.
    private static readonly WordTable Table = WordTable.FromVectors(
    [
        ("apple", false, [1, 0, 0]),
        ("banana", false, [0.9f, 0.1f, 0]),
        ("car", false, [0, 1, 0]),
        ("chair", false, [0, 0, 1]),
        ("fruit", true, [1, 0, 0]),
        ("drive", true, [0.3f, 1, 0]),
    ]);

    private static GuessBoard Board()
    {
        var board = new GuessBoard();
        board.Add("apple, banana, car, chair, zorbleflux");
        return board;
    }

    [Fact]
    public void RanksTheWordsStillInPlayBestFirst()
    {
        var search = Guesser.Rank(Table, Board(), "fruit");
        Assert.Equal(["APPLE", "BANANA", "CAR", "CHAIR"], search.Guesses.Select(g => g.Word));
        Assert.Equal([1, 2, 3, 4], search.Guesses.Select(g => g.Rank));
        Assert.Equal(Strength.Strong, search.Guesses[0].Strength);
        Assert.Equal(Strength.Unlikely, search.Guesses[3].Strength);
        Assert.Equal(0, search.Guesses[0].Tile);
        Assert.Null(search.Problem);
    }

    [Fact]
    public void LeavesOutWhatHasBeenMarked()
    {
        var board = Board();
        board.Tiles[0].Mark = Colour.Red;
        var search = Guesser.Rank(Table, board, "fruit");
        Assert.Equal("BANANA", search.Guesses[0].Word);
        Assert.DoesNotContain(search.Guesses, g => g.Word == "APPLE");
    }

    [Fact]
    public void SaysWhichBoardWordsItDoesNotKnow()
    {
        var search = Guesser.Rank(Table, Board(), "drive");
        Assert.Equal(["ZORBLEFLUX"], search.Unknown);
        Assert.Equal("CAR", search.Guesses[0].Word);
    }

    [Fact]
    public void SaysWhenTheClueIsUnknownEmptyOrOnTheBoard()
    {
        Assert.Contains("isn't a word it knows", Guesser.Rank(Table, Board(), "zzzq").Problem);
        Assert.Contains("Type the clue", Guesser.Rank(Table, Board(), "  ").Problem);
        var onBoard = Guesser.Rank(Table, Board(), "Apple");
        Assert.Contains("on the board itself", onBoard.Problem);
        Assert.DoesNotContain(onBoard.Guesses, g => g.Word == "APPLE");
    }

    [Fact]
    public void SaysWhenNothingIsLeft()
    {
        Assert.Contains("no words", Guesser.Rank(Table, new GuessBoard(), "fruit").Problem);
        var board = Board();
        foreach (var tile in board.Tiles.Where(t => !t.IsEmpty)) tile.Mark = Colour.Neutral;
        Assert.Contains("has been marked", Guesser.Rank(Table, board, "fruit").Problem);
    }

    [Theory]
    [InlineData(0.55f, Strength.Strong)]
    [InlineData(0.30f, Strength.Likely)]
    [InlineData(0.22f, Strength.Weak)]
    [InlineData(0.05f, Strength.Unlikely)]
    public void PutsScoresInBands(float similarity, Strength expected) => Assert.Equal(expected, Guesser.StrengthOf(similarity));
}

public sealed class BuiltinGuesserTests
{
    [Theory]
    [InlineData("music", "ORCHESTRA", "PIANO")]
    [InlineData("sweet", "HONEY", "LEMON")]
    [InlineData("knight", "DRAGON", null)]
    [InlineData("mountain", "CANYON", null)]
    public void PointsToTheObviousWordsOnTheSampleBoard(string clue, string first, string? second)
    {
        var search = Guesser.Rank(WordTable.Load(), GuessBoard.Sample(), clue);
        Assert.Equal(first, search.Guesses[0].Word);
        Assert.Equal(Strength.Strong, search.Guesses[0].Strength);
        if (second is not null) Assert.Equal(second, search.Guesses[1].Word);
    }
}
