using Bingo.Core;

namespace Bingo.Core.Tests;

public sealed class BingoPatternTests
{
    private static BingoPattern CreateFullCard() =>
        BingoPattern.Create("#####", "#####", "#####", "#####", "#####");

    [Fact]
    public void Create_RejectsWrongNumberOfRows() =>
        Assert.Throws<ArgumentException>(() => BingoPattern.Create(".....", "....."));

    [Fact]
    public void Create_RejectsWrongRowLength() =>
        Assert.Throws<ArgumentException>(() => BingoPattern.Create("....", ".....", ".....", ".....", "....."));

    [Fact]
    public void Create_RejectsInvalidCharacters() =>
        Assert.Throws<ArgumentException>(() => BingoPattern.Create("..x..", ".....", ".....", ".....", "....."));

    [Fact]
    public void Create_RejectsNullRowsArray() =>
        Assert.Throws<ArgumentNullException>(() => BingoPattern.Create((string[])null!));

    [Fact]
    public void Create_ExposesTwentyFiveCells()
    {
        var pattern = CreateFullCard();

        Assert.Equal(25, pattern.Cells.Count);
        Assert.All(pattern.Cells, cell => Assert.True(cell));
        Assert.Equal(25, pattern.MarkedCount);
    }

    [Fact]
    public void Create_ReadsCellsByRowAndColumn()
    {
        var pattern = BingoPattern.Create(
            ".....",
            ".....",
            "#####",
            ".....",
            ".....");

        Assert.Equal(5, pattern.MarkedCount);
        Assert.All(Enumerable.Range(0, 5), column => Assert.True(pattern.IsMarked(2, column)));
        Assert.False(pattern.IsMarked(0, 0));
        Assert.False(pattern.IsMarked(4, 4));
    }

    [Fact]
    public void Create_WithoutLabel_LeavesLabelEmpty() => Assert.Null(BingoPattern.Create(".....", ".....", ".....", ".....", ".....").Label);

    [Fact]
    public void Create_WithLabel_StoresIt()
    {
        var pattern = BingoPattern.Create("Fila 3", [".....", ".....", "#####", ".....", "....."]);

        Assert.Equal("Fila 3", pattern.Label);
    }
}
