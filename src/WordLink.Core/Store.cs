using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WordLink;

/// <summary>The settings: the Anthropic API key, kept encrypted for the Windows account (the program does that, with
/// DPAPI, before it gets here), and which side was open last: "give" (finding a clue) or "guess".</summary>
public sealed record Settings(string ProtectedKey = "", string View = "give");

/// <summary>
/// Where word-link keeps what it remembers: <c>%LOCALAPPDATA%\Strongthium\word-link\</c>, with the board as
/// board.json, the guess board as guess.json and the settings as settings.json. Nothing else is written anywhere.
/// </summary>
public sealed class Store(string folder)
{
    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "Strongthium", "word-link");

    public string Folder { get; } = folder;

    private string BoardFile => Path.Combine(Folder, "board.json");

    private string GuessFile => Path.Combine(Folder, "guess.json");

    private string SettingsFile => Path.Combine(Folder, "settings.json");

    /// <summary>The board last saved, or an empty one if there isn't one or it can't be read.</summary>
    public Board LoadBoard()
    {
        try
        {
            return File.Exists(BoardFile) ? Board.FromJson(File.ReadAllText(BoardFile)) : new Board();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            return new Board();
        }
    }

    public void SaveBoard(Board board) => Write(BoardFile, board.ToJson());

    /// <summary>The guess board last saved, or an empty one if there isn't one or it can't be read.</summary>
    public GuessBoard LoadGuess()
    {
        try
        {
            return File.Exists(GuessFile) ? GuessBoard.FromJson(File.ReadAllText(GuessFile)) : new GuessBoard();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            return new GuessBoard();
        }
    }

    public void SaveGuess(GuessBoard board) => Write(GuessFile, board.ToJson());

    public Settings LoadSettings()
    {
        try
        {
            return File.Exists(SettingsFile) ? JsonSerializer.Deserialize(File.ReadAllText(SettingsFile), StoreJson.Default.Settings) ?? new() : new();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }

    public void SaveSettings(Settings settings) => Write(SettingsFile, JsonSerializer.Serialize(settings, StoreJson.Default.Settings));

    /// <summary>Writes beside the file and then moves it into place, so a crash never leaves half a file.</summary>
    private void Write(string path, string text)
    {
        Directory.CreateDirectory(Folder);
        var temporary = path + ".new";
        File.WriteAllText(temporary, text);
        File.Move(temporary, path, overwrite: true);
    }
}

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(Settings))]
internal sealed partial class StoreJson : JsonSerializerContext;
