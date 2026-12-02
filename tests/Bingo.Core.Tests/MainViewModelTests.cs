using Bingo.App.Services;
using Bingo.App.ViewModels;
using Bingo.Core;

namespace Bingo.Core.Tests;

/// <summary>Doble de prueba de <see cref="IDialogService"/>: simula la respuesta del usuario.</summary>
internal sealed class FakeDialogService : IDialogService
{
    public bool ConfirmResult { get; set; } = true;

    public int ConfirmCalls { get; private set; }

    public BingoFigure? FigureToReturn { get; set; }

    public int RequestFigureCalls { get; private set; }

    public BingoFigure? LastRequestedCurrentFigure { get; private set; }

    public bool Confirm(string title, string message, string acceptText = "Sí, continuar")
    {
        ConfirmCalls++;
        return ConfirmResult;
    }

    public BingoFigure? RequestFigure(BingoFigure current)
    {
        RequestFigureCalls++;
        LastRequestedCurrentFigure = current;
        return FigureToReturn;
    }
}

public sealed class MainViewModelTests
{
    private static (MainViewModel ViewModel, FakeDialogService Dialogs) CreateViewModel()
    {
        var dialogs = new FakeDialogService();
        return (new MainViewModel(dialogs), dialogs);
    }

    /// <summary>Simula el clic en la bola del número indicado.</summary>
    private static void Mark(MainViewModel viewModel, int number) =>
        viewModel.MarkCellCommand.Execute(viewModel.Cells.Single(cell => cell.Value == number));

    [Fact]
    public void Constructor_BuildsEightyCellsWithFivePlaceholders()
    {
        var (viewModel, _) = CreateViewModel();

        Assert.Equal(80, viewModel.Cells.Count);
        Assert.Equal(75, viewModel.Cells.Count(cell => !cell.IsPlaceholder));
        Assert.Equal(5, viewModel.Cells.Count(cell => cell.IsPlaceholder));
        Assert.Equal(1, viewModel.Cells[0].Value);
        Assert.Equal(80, viewModel.Cells[^1].Value);
    }

    [Fact]
    public void Constructor_ShowsDefaultFigureAndEmptyBoard()
    {
        var (viewModel, _) = CreateViewModel();

        Assert.Equal("Línea · 5 en línea", viewModel.FigureName);
        Assert.False(viewModel.HasDrawnNumbers);
        Assert.Equal("0 / 75", viewModel.CounterText);
        Assert.Equal("—", viewModel.LastNumberText);
        Assert.Equal("—", viewModel.PreviousNumberText);
    }

    [Fact]
    public void Constructor_UsesTheAnyLineFigureWithTwelveForms()
    {
        var (viewModel, _) = CreateViewModel();

        Assert.Equal("linea-5", viewModel.CurrentFigure.Key);
        Assert.Equal(12, viewModel.CurrentFigure.Patterns.Count);
        Assert.False(viewModel.CurrentFigure.IsSinglePattern);
    }

    [Fact]
    public void MarkCell_RegistersTheClickedNumber()
    {
        var (viewModel, _) = CreateViewModel();

        Mark(viewModel, 47);

        Assert.Equal(47, viewModel.LastNumber);
        Assert.Equal("47", viewModel.LastNumberText);
        Assert.Equal("1 / 75", viewModel.CounterText);
        Assert.True(viewModel.Cells.Single(cell => cell.Value == 47).IsDrawn);
        Assert.Contains("registrado", viewModel.StatusMessage);
    }

    [Fact]
    public void MarkCell_IgnoresPlaceholderCell()
    {
        var (viewModel, _) = CreateViewModel();
        var placeholder = viewModel.Cells.First(cell => cell.IsPlaceholder);

        viewModel.MarkCellCommand.Execute(placeholder);

        Assert.False(viewModel.HasDrawnNumbers);
    }

    [Fact]
    public void MarkCell_WarnsWhenCellAlreadyDrawn()
    {
        var (viewModel, _) = CreateViewModel();
        Mark(viewModel, 5);

        Mark(viewModel, 5);

        Assert.Equal("1 / 75", viewModel.CounterText);
        Assert.Contains("ya está cantado", viewModel.StatusMessage);
    }

    [Fact]
    public void MarkCell_KeepsLastTwoNumbers()
    {
        var (viewModel, _) = CreateViewModel();

        Mark(viewModel, 8);
        Mark(viewModel, 21);
        Mark(viewModel, 64);

        Assert.Equal(64, viewModel.LastNumber);
        Assert.Equal(21, viewModel.PreviousNumber);
        Assert.Equal("64", viewModel.LastNumberText);
        Assert.Equal("21", viewModel.PreviousNumberText);
    }

    [Fact]
    public void MarkCell_MarksOnlyTheLastDrawnCell()
    {
        var (viewModel, _) = CreateViewModel();

        Mark(viewModel, 8);
        Mark(viewModel, 21);

        Assert.Single(viewModel.Cells, cell => cell.IsLast);
        Assert.Equal(21, viewModel.Cells.Single(cell => cell.IsLast).Value);
        Assert.Equal(1, viewModel.Cells.Single(cell => cell.Value == 8).DrawOrder);
        Assert.Equal(2, viewModel.Cells.Single(cell => cell.Value == 21).DrawOrder);
    }

    [Fact]
    public void MarkCell_UpdatesTheTooltipWithTheDrawPosition()
    {
        var (viewModel, _) = CreateViewModel();

        Mark(viewModel, 8);
        Mark(viewModel, 21);

        Assert.Equal("Número 8 · salió en la posición 1", viewModel.Cells.Single(cell => cell.Value == 8).Description);
        Assert.Equal("Número 30 · sin cantar", viewModel.Cells.Single(cell => cell.Value == 30).Description);
    }

    [Fact]
    public void Undo_IsDisabledOnEmptyBoard()
    {
        var (viewModel, _) = CreateViewModel();

        Assert.False(viewModel.UndoCommand.CanExecute(null));
    }

    [Fact]
    public void Undo_RemovesNumbersOneByOne()
    {
        var (viewModel, _) = CreateViewModel();
        Mark(viewModel, 14);
        Mark(viewModel, 15);

        viewModel.UndoCommand.Execute(null);

        Assert.Equal(14, viewModel.LastNumber);
        Assert.Null(viewModel.PreviousNumber);
        Assert.False(viewModel.Cells.Single(cell => cell.Value == 15).IsDrawn);
        Assert.True(viewModel.UndoCommand.CanExecute(null));

        viewModel.UndoCommand.Execute(null);

        Assert.False(viewModel.HasDrawnNumbers);
        Assert.False(viewModel.UndoCommand.CanExecute(null));
        Assert.Equal("0 / 75", viewModel.CounterText);
    }
}
