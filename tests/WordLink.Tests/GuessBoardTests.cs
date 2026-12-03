namespace Strongthium.WordLink.Tests;

public sealed class GuessBoardTests
{
    [Fact]
    public void WordsGoIntoTheEmptyTilesInOrder()
    {
        var board = new GuessBoard();
        Assert.Equal((3, 0), board.Add("ocean, piano\nice cream"));
        Assert.Equal(["OCEAN", "PIANO", "ICE CREAM", ""], board.Tiles.Take(4).Select(t => t.Text));

        board.Remove(1);
        Assert.Equal((1, 0), board.Add("rocket"));
        Assert.Equal("ROCKET", board.Tiles[1].Text);
        Assert.Equal(3, board.WordCount);
    }

    [Fact]
    public void LeavesOutWordsAlreadyThereAndBeyondTwentyFive()
    {
        var board = new GuessBoard();
        board.Add(string.Join(", ", Enumerable.Range(1, 24).Select(i => "word" + (char)('a' + i))));
        Assert.Equal((1, 2), board.Add("WORDB, last, extra, more"));
        Assert.Equal(GuessBoard.Size, board.WordCount);
        Assert.Equal("LAST", board.Tiles[24].Text);
    }

    [Fact]
    public void AClickGoesBlueRedWhiteBlackThenUnmarked()
    {
        Colour? mark = null;
        var seen = new List<Colour?>();
        for (var i = 0; i < 5; i++) seen.Add(mark = GuessBoard.Next(mark));
        Assert.Equal([Colour.Blue, Colour.Red, Colour.Neutral, Colour.Black, null], seen);
    }

    [Fact]
    public void RemovingAWordClearsItsMark()
    {
        var board = new GuessBoard();
        board.Add("ocean");
        board.Tiles[0].Mark = Colour.Red;
        board.Remove(0);
        Assert.True(board.Tiles[0].IsEmpty);
        Assert.Null(board.Tiles[0].Mark);
    }

    [Fact]
    public void SavesAndReadsBack()
    {
        var copy = GuessBoard.FromJson(GuessBoard.Sample().ToJson());
        Assert.Equal(GuessBoard.Sample().Tiles.Select(t => (t.Text, t.Mark)), copy.Tiles.Select(t => (t.Text, t.Mark)));
        Assert.Contains("\"mark\": \"Red\"", GuessBoard.Sample().ToJson());
    }

    [Fact]
    public void AShortOrOddFileStillGivesTwentyFiveTiles()
    {
        var board = GuessBoard.FromJson("""{ "tiles": [ { "text": " ocean ", "mark": "Blue" }, { "text": "", "mark": "Red" } ] }""");
        Assert.Equal(GuessBoard.Size, board.Tiles.Length);
        Assert.Equal(("OCEAN", Colour.Blue), (board.Tiles[0].Text, board.Tiles[0].Mark));
        Assert.Null(board.Tiles[1].Mark);
        Assert.Equal(1, board.WordCount);
    }

    [Fact]
    public void NewGameEmptiesEveryTile()
    {
        var board = GuessBoard.Sample();
        board.NewGame();
        Assert.Equal(0, board.WordCount);
        Assert.All(board.Tiles, t => Assert.Null(t.Mark));
    }
}
