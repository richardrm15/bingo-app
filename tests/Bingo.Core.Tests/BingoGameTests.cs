using Bingo.Core;

namespace Bingo.Core.Tests;

public sealed class BingoGameTests
{
    private static BingoGame CreateGame() => new(FigureCatalog.Default);

    [Fact]
    public void TryDraw_RegistersValidNumber()
    {
        var game = CreateGame();

        var result = game.TryDraw(42);

        Assert.Equal(DrawResult.Ok, result);
        Assert.True(game.IsDrawn(42));
        Assert.Equal(1, game.DrawnCount);
        Assert.Equal([42], game.DrawOrder);
    }

    [Fact]
    public void TryDraw_RejectsDuplicateNumber()
    {
        var game = CreateGame();
        game.TryDraw(7);

        var result = game.TryDraw(7);

        Assert.Equal(DrawResult.AlreadyDrawn, result);
        Assert.Equal(1, game.DrawnCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(76)]
    [InlineData(int.MaxValue)]
    public void TryDraw_RejectsNumberOutOfRange(int number)
    {
        var game = CreateGame();

        var result = game.TryDraw(number);

        Assert.Equal(DrawResult.OutOfRange, result);
        Assert.False(game.IsDrawn(number));
        Assert.Equal(0, game.DrawnCount);
    }

    [Fact]
    public void TryDraw_KeepsDrawOrder()
    {
        var game = CreateGame();

        game.TryDraw(10);
        game.TryDraw(3);
        game.TryDraw(75);

        Assert.Equal([10, 3, 75], game.DrawOrder);
    }

    [Fact]
    public void GetLastDrawn_ReturnsMostRecentFirst()
    {
        var game = CreateGame();
        foreach (var number in new[] { 5, 18, 33, 60 })
        {
            game.TryDraw(number);
        }

        var lastTwo = game.GetLastDrawn(2);

        Assert.Equal([60, 33], lastTwo);
    }

    [Fact]
    public void GetLastDrawn_HandlesFewerNumbersThanRequested()
    {
        var game = CreateGame();
        Assert.Empty(game.GetLastDrawn(2));

        game.TryDraw(9);
        Assert.Equal([9], game.GetLastDrawn(2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void GetLastDrawn_ReturnsEmptyWhenCountIsNotPositive(int count)
    {
        var game = CreateGame();
        game.TryDraw(11);

        Assert.Empty(game.GetLastDrawn(count));
    }

    [Fact]
    public void TryUndo_RemovesLastNumberOnly()
    {
        var game = CreateGame();
        game.TryDraw(4);
        game.TryDraw(5);

        var undone = game.TryUndo(out var number);

        Assert.True(undone);
        Assert.Equal(5, number);
        Assert.False(game.IsDrawn(5));
        Assert.True(game.IsDrawn(4));
        Assert.Equal(1, game.DrawnCount);
    }

    [Fact]
    public void TryUndo_ReturnsFalseWhenBoardIsEmpty()
    {
        var game = CreateGame();

        var undone = game.TryUndo(out var number);

        Assert.False(undone);
        Assert.Equal(0, number);
        Assert.Equal(0, game.DrawnCount);
    }

    [Fact]
    public void Reset_ClearsNumbersAndSetsFigure()
    {
        var game = CreateGame();
        game.TryDraw(1);
        game.TryDraw(2);
        var figure = FigureCatalog.FindByKey("cruz")!;

        game.Reset(figure);

        Assert.Equal(0, game.DrawnCount);
        Assert.Empty(game.DrawOrder);
        Assert.Empty(game.GetLastDrawn(2));
        Assert.False(game.IsDrawn(1));
        Assert.Same(figure, game.Figure);
    }

    [Fact]
    public void TryDraw_CanDrawAllSeventyFiveNumbers()
    {
        var game = CreateGame();

        for (var number = BingoGame.MinNumber; number <= BingoGame.MaxNumber; number++)
        {
            Assert.Equal(DrawResult.Ok, game.TryDraw(number));
        }

        Assert.Equal(BingoGame.NumberCount, game.DrawnCount);
        Assert.True(game.IsFinished);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(75, true)]
    [InlineData(0, false)]
    [InlineData(76, false)]
    public void IsValidNumber_UsesInclusiveRange(int number, bool expected) =>
        Assert.Equal(expected, BingoGame.IsValidNumber(number));

    [Fact]
    public void Constructor_ThrowsWithoutFigure() =>
        Assert.Throws<ArgumentNullException>(() => new BingoGame(null!));
}
