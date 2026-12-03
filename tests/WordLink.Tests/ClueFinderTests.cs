namespace Strongthium.WordLink.Tests;

public sealed class ClueFinderTests
{
    // Five directions: fruit, vehicle, danger, a little apart for apples and bananas, and furniture.
    private static readonly WordTable Table = WordTable.FromVectors(
    [
        ("apple", false, [1, 0, 0, 0.3f, 0]),
        ("banana", false, [1, 0, 0, -0.3f, 0]),
        ("car", false, [0, 1, 0, 0, 0]),
        ("bomb", false, [0, 0, 1, 0, 0]),
        ("chair", false, [0, 0, 0, 0, 1]),
        ("fruit", true, [1, 0, 0, 0, 0]),
        ("orchard", true, [1, 0, 0, 0.5f, 0]),
        ("danger", true, [0.7f, 0, 0.7f, 0, 0]),
        ("vehicle", true, [0, 1, 0, 0, 0]),
        ("apples", true, [1, 0, 0, 0.3f, 0]),
    ]);

    private static Board Board()
    {
        var board = new Board();
        board.Add(Colour.Red, "apple, banana");
        board.Add(Colour.Blue, "car");
        board.Add(Colour.Neutral, "chair");
        board.Add(Colour.Black, "bomb");
        return board;
    }

    [Fact]
    public void FindsTheWordThatLinksBoth()
    {
        var search = ClueFinder.Find(Table, Board(), Colour.Red, Boldness.Normal);
        var best = search.Clues[0];
        Assert.Equal("fruit", best.Word);
        Assert.Equal(2, best.Count);
        Assert.Equal(["APPLE", "BANANA"], best.Links.Order());
        Assert.Null(search.Problem);
    }

    [Theory]
    [InlineData(Boldness.Careful)]
    [InlineData(Boldness.Normal)]
    [InlineData(Boldness.Bold)]
    public void NeverSuggestsAWordNearTheBlackOneOrABoardWordsForm(Boldness boldness)
    {
        var words = ClueFinder.Find(Table, Board(), Colour.Red, boldness).Clues.Select(c => c.Word).ToList();
        Assert.DoesNotContain("danger", words);
        Assert.DoesNotContain("apples", words);
        Assert.DoesNotContain("vehicle", words);
    }

    [Fact]
    public void LeavesOutGuessedWords()
    {
        var board = Board();
        board.Words.Single(w => w.Text == "BANANA").Guessed = true;
        var best = ClueFinder.Find(Table, board, Colour.Red, Boldness.Normal).Clues[0];
        Assert.Equal(["APPLE"], best.Links);
    }

    [Fact]
    public void GivesTheOtherTeamItsOwnClue() =>
        Assert.Equal("vehicle", ClueFinder.Find(Table, Board(), Colour.Blue, Boldness.Normal).Clues[0].Word);

    [Fact]
    public void SaysWhenThereIsNothingToLink()
    {
        var board = Board();
        foreach (var word in board.Of(Colour.Red)) word.Guessed = true;
        var search = ClueFinder.Find(Table, board, Colour.Red, Boldness.Normal);
        Assert.Empty(search.Clues);
        Assert.Contains("no unguessed red words", search.Problem);
    }

    [Fact]
    public void ListsWordsTheTableDoesNotKnow()
    {
        var board = Board();
        board.Add(Colour.Neutral, "zyzzyva");
        Assert.Equal(["ZYZZYVA"], ClueFinder.Find(Table, board, Colour.Red, Boldness.Normal).Unknown);
    }

    [Fact]
    public void CarefulWantsMoreRoomThanBold()
    {
        var careful = ClueFinder.For(Boldness.Careful);
        var normal = ClueFinder.For(Boldness.Normal);
        var bold = ClueFinder.For(Boldness.Bold);
        Assert.True(careful.Black > normal.Black && normal.Black > bold.Black);
        Assert.True(careful.Floor > normal.Floor && normal.Floor > bold.Floor);
        Assert.True(bold.Black > bold.Opponent && bold.Opponent >= bold.Neutral);
    }
}

/// <summary>The table inside the program.</summary>
public sealed class BuiltinTableTests
{
    private static readonly WordTable Table = WordTable.Load();

    [Fact]
    public void HoldsFortyThousandWords()
    {
        Assert.Equal(40_000, Table.Count);
        Assert.InRange(Table.Candidates.Count, 10_000, 15_000);
        Assert.True(Table.Contains("ocean"));
    }

    [Theory]
    [InlineData("ocean", "sea", "piano")]
    [InlineData("piano", "violin", "castle")]
    [InlineData("honey", "lemon", "rocket")]
    public void KnowsWhatIsRelated(string word, string near, string far)
    {
        var index = Enumerable.Range(0, Table.Count).First(i => Table.Word(i) == word);
        Assert.True(Table.Similarity(index, Table.Vector(near)!) > Table.Similarity(index, Table.Vector(far)!) + 0.3);
    }

    [Fact]
    public void KnowsCardsOfTwoWords() => Assert.NotNull(Table.Vector("ICE CREAM"));

    [Fact]
    public void SuggestsNoStopWordsOrBlockedWords()
    {
        var suggested = Table.Candidates.Select(Table.Word).ToHashSet();
        Assert.DoesNotContain("the", suggested);
        Assert.DoesNotContain("which", suggested);
        Assert.DoesNotContain("porn", suggested);
        Assert.Contains("ferry", suggested);
    }

    [Fact]
    public void FindsSafeCluesForTheSample()
    {
        var board = Strongthium.WordLink.Board.Sample();
        foreach (var boldness in Enum.GetValues<Boldness>())
        {
            var search = ClueFinder.Find(Table, board, Colour.Red, boldness);
            Assert.NotEmpty(search.Clues);
            Assert.Empty(search.Unknown);
            Assert.All(search.Clues, c => Assert.True(ClueRules.Allowed(c.Word, board.Words.Select(w => w.Text))));
        }
    }
}
