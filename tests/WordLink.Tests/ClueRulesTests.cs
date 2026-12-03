namespace Strongthium.WordLink.Tests;

public sealed class ClueRulesTests
{
    [Theory]
    [InlineData("  Ice-Cream ", "ice cream")]
    [InlineData("O'Brien", "obrien")]
    [InlineData("ROCKET", "rocket")]
    [InlineData("new   york", "new york")]
    public void Normalizes(string text, string expected) => Assert.Equal(expected, ClueRules.Normalize(text));

    [Theory]
    [InlineData("ocean", "OCEAN")]
    [InlineData("runs", "RUN")]
    [InlineData("berries", "BERRY")]
    [InlineData("sea", "SEAHORSE")]
    [InlineData("horses", "SEAHORSE")]
    [InlineData("pianos", "PIANO")]
    [InlineData("cream", "ICE CREAM")]
    [InlineData("icecream", "ICE CREAM")]
    [InlineData("two words", "PIANO")]
    [InlineData("", "PIANO")]
    public void RefusesCluesTooCloseToABoardWord(string clue, string board) => Assert.False(ClueRules.Allowed(clue, [board]));

    [Theory]
    [InlineData("water", "OCEAN")]
    [InlineData("art", "PARTY")]
    [InlineData("ox", "BOX")]
    [InlineData("symphony", "PIANO")]
    public void AllowsUnrelatedSpellings(string clue, string board) => Assert.True(ClueRules.Allowed(clue, [board]));

    [Fact]
    public void SaysWhichWordItClashesWith() => Assert.Equal("CASTLE", ClueRules.Conflict("castles", ["OCEAN", "CASTLE"]));
}
