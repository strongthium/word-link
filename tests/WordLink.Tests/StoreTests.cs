namespace Strongthium.WordLink.Tests;

public sealed class StoreTests : IDisposable
{
    private readonly string folder = Path.Combine(Directory.CreateTempSubdirectory("word-link-tests-").FullName, "word-link");

    public void Dispose() => Directory.Delete(Path.GetDirectoryName(folder)!, recursive: true);

    [Fact]
    public void StartsEmptyAndKeepsWhatIsSaved()
    {
        var store = new Store(folder);
        Assert.Empty(store.LoadBoard().Words);
        Assert.Equal("", store.LoadSettings().ProtectedKey);

        store.SaveBoard(Board.Sample());
        store.SaveSettings(new Settings("c2VjcmV0"));
        Assert.Equal(25, new Store(folder).LoadBoard().Words.Count);
        Assert.Equal("c2VjcmV0", new Store(folder).LoadSettings().ProtectedKey);
        Assert.Equal(["board.json", "settings.json"], Directory.GetFiles(folder).Select(Path.GetFileName).Order());
    }

    [Fact]
    public void ADamagedFileGivesAnEmptyBoard()
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "board.json"), "{ not json");
        Assert.Empty(new Store(folder).LoadBoard().Words);
    }
}
