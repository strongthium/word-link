namespace Strongthium.WordLink.Tests;

public sealed class BoardTests
{
    [Theory]
    [InlineData("ocean, piano,rocket", new[] { "ocean", "piano", "rocket" })]
    [InlineData("ocean\npiano\r\nrocket", new[] { "ocean", "piano", "rocket" })]
    [InlineData("ocean piano rocket", new[] { "ocean", "piano", "rocket" })]
    [InlineData("ice cream", new[] { "ice cream" })]
    [InlineData("  ", new string[0])]
    public void SplitsWhatIsTyped(string typed, string[] expected) => Assert.Equal(expected, Board.Split(typed));

    [Fact]
    public void AddsInCapitalsAndLeavesOutWordsAlreadyOnTheBoard()
    {
        var board = new Board();
        Assert.Equal(2, board.Add(Colour.Red, "ocean, piano").Count);
        var added = board.Add(Colour.Blue, "Ocean, ice  cream");
        Assert.Equal("ICE CREAM", Assert.Single(added).Text);
        Assert.Equal(Colour.Blue, added[0].Colour);
        Assert.Equal(3, board.Words.Count);
    }

    [Fact]
    public void KeepsEverythingWhenSaved()
    {
        var board = Board.Sample();
        board.Team = Colour.Blue;
        board.Boldness = Boldness.Bold;
        board.Words[3].Guessed = true;
        var again = Board.FromJson(board.ToJson());
        Assert.Equal(board.Words.Select(w => (w.Text, w.Colour, w.Guessed)), again.Words.Select(w => (w.Text, w.Colour, w.Guessed)));
        Assert.Equal(Colour.Blue, again.Team);
        Assert.Equal(Boldness.Bold, again.Boldness);
    }

    [Fact]
    public void TheSampleHasTheUsualSplit()
    {
        var board = Board.Sample();
        Assert.Equal([9, 8, 7, 1], new[] { Colour.Red, Colour.Blue, Colour.Neutral, Colour.Black }.Select(c => board.Of(c).Count()));
    }
}
