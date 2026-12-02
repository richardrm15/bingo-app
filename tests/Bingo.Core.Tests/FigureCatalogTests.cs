using Bingo.Core;

namespace Bingo.Core.Tests;

public sealed class FigureCatalogTests
{
    private const string AnyLineKey = "linea-5";

    private static BingoFigure AnyLine => FigureCatalog.FindByKey(AnyLineKey)!;

    [Fact]
    public void All_ContainsNineFigures() => Assert.Equal(9, FigureCatalog.All.Count);

    [Fact]
    public void All_KeysAreUnique() =>
        Assert.Equal(FigureCatalog.All.Count, FigureCatalog.All.Select(figure => figure.Key).Distinct().Count());

    [Fact]
    public void All_PatternsHaveTwentyFiveCells() =>
        Assert.All(FigureCatalog.All, figure =>
            Assert.All(figure.Patterns, pattern => Assert.Equal(25, pattern.Cells.Count)));

    [Fact]
    public void All_PatternsMarkAtLeastOneCell() =>
        Assert.All(FigureCatalog.All, figure =>
            Assert.All(figure.Patterns, pattern => Assert.True(pattern.MarkedCount > 0, figure.Name)));

    [Fact]
    public void All_NamesAndDescriptionsAreFilled() =>
        Assert.All(FigureCatalog.All, figure =>
        {
            Assert.False(string.IsNullOrWhiteSpace(figure.Name));
            Assert.False(string.IsNullOrWhiteSpace(figure.Description));
        });

    [Fact]
    public void Default_IsTheAnyLineFigure() => Assert.Equal(AnyLineKey, FigureCatalog.Default.Key);

    [Fact]
    public void FindByKey_IsCaseInsensitive() => Assert.NotNull(FigureCatalog.FindByKey("CRUZ"));

    [Fact]
    public void FindByKey_ReturnsNullForUnknownKey() => Assert.Null(FigureCatalog.FindByKey("no-existe"));

    [Fact]
    public void AnyLine_HasTwelvePatterns() => Assert.Equal(12, AnyLine.Patterns.Count);

    [Fact]
    public void AnyLine_IsNotASinglePatternFigure() => Assert.False(AnyLine.IsSinglePattern);

    [Fact]
    public void AnyLine_EachPatternMarksFiveCells() =>
        Assert.All(AnyLine.Patterns, pattern => Assert.Equal(5, pattern.MarkedCount));

    [Fact]
    public void AnyLine_PatternsAreDistinct() =>
        Assert.Equal(12, AnyLine.Patterns.Select(Signature).Distinct().Count());

    [Fact]
    public void AnyLine_HasALabelForEveryPattern() =>
        Assert.All(AnyLine.Patterns, pattern => Assert.False(string.IsNullOrWhiteSpace(pattern.Label)));

    [Fact]
    public void AnyLine_IncludesEveryRow()
    {
        for (var row = 0; row < BingoPattern.RowCount; row++)
        {
            var targetRow = row;
            Assert.Contains(
                AnyLine.Patterns,
                pattern => Enumerable.Range(0, BingoPattern.ColumnCount).All(column => pattern.IsMarked(targetRow, column)));
        }
    }

    [Fact]
    public void AnyLine_IncludesEveryColumn()
    {
        for (var column = 0; column < BingoPattern.ColumnCount; column++)
        {
            var targetColumn = column;
            Assert.Contains(
                AnyLine.Patterns,
                pattern => Enumerable.Range(0, BingoPattern.RowCount).All(row => pattern.IsMarked(row, targetColumn)));
        }
    }

    [Fact]
    public void AnyLine_IncludesBothDiagonals()
    {
        Assert.Contains(AnyLine.Patterns, pattern =>
            Enumerable.Range(0, BingoPattern.RowCount).All(index => pattern.IsMarked(index, index)));

        Assert.Contains(AnyLine.Patterns, pattern =>
            Enumerable.Range(0, BingoPattern.RowCount).All(index => pattern.IsMarked(index, BingoPattern.ColumnCount - 1 - index)));
    }

    [Fact]
    public void AnyLine_UsesADiagonalAsExamplePattern()
    {
        var example = AnyLine.ExamplePattern;

        Assert.Equal(5, example.MarkedCount);
        Assert.All(
            Enumerable.Range(0, BingoPattern.RowCount),
            index => Assert.True(example.IsMarked(index, index)));
    }

    [Fact]
    public void AnyLine_ExamplePatternIsOneOfItsPatterns() =>
        Assert.Contains(AnyLine.Patterns, pattern => ReferenceEquals(pattern, AnyLine.ExamplePattern));

    [Fact]
    public void CreateFromPatterns_RejectsExamplePatternThatIsNotPartOfTheFigure()
    {
        var patterns = new[]
        {
            BingoPattern.Create("#####", "#####", "#####", "#####", "#####"),
            BingoPattern.Create(".....", ".....", ".....", ".....", "#####"),
        };
        var foreign = BingoPattern.Create("#....", ".....", ".....", ".....", ".....");

        Assert.Throws<ArgumentException>(() => BingoFigure.CreateFromPatterns("x", "X", "X", patterns, foreign));
    }

    [Fact]
    public void ClassicFigures_HaveASinglePattern() =>
        Assert.All(FigureCatalog.All.Where(figure => figure.Key != AnyLineKey), figure =>
        {
            Assert.True(figure.IsSinglePattern, figure.Name);
            Assert.Single(figure.Patterns);
            Assert.Same(figure.Patterns[0], figure.ExamplePattern);
        });

    [Fact]
    public void Cross_HasNineMarkedCells()
    {
        var cross = FigureCatalog.FindByKey("cruz")!.ExamplePattern;

        Assert.Equal(9, cross.MarkedCount);
        Assert.True(cross.IsMarked(2, 2));
        Assert.True(cross.IsMarked(0, 2));
        Assert.False(cross.IsMarked(0, 0));
    }

    [Fact]
    public void FourCorners_MarksOnlyCorners()
    {
        var corners = FigureCatalog.FindByKey("cuatro-esquinas")!.ExamplePattern;

        Assert.Equal(4, corners.MarkedCount);
        Assert.True(corners.IsMarked(0, 0));
        Assert.True(corners.IsMarked(0, 4));
        Assert.True(corners.IsMarked(4, 0));
        Assert.True(corners.IsMarked(4, 4));
        Assert.False(corners.IsMarked(2, 2));
    }

    [Fact]
    public void CreateFromPatterns_RejectsEmptyCollection() =>
        Assert.Throws<ArgumentException>(() => BingoFigure.CreateFromPatterns("x", "X", "X", []));

    [Fact]
    public void CreateFromPatterns_RejectsNullPattern() =>
        Assert.Throws<ArgumentException>(() => BingoFigure.CreateFromPatterns("x", "X", "X", [null!]));

    [Fact]
    public void CreateFromPatterns_RejectsEmptyKey()
    {
        var pattern = BingoPattern.Create("#####", "#####", "#####", "#####", "#####");

        Assert.Throws<ArgumentException>(() => BingoFigure.CreateFromPatterns(" ", "X", "X", [pattern]));
    }

    private static string Signature(BingoPattern pattern) =>
        string.Concat(pattern.Cells.Select(static marked => marked ? '#' : '.'));
}
