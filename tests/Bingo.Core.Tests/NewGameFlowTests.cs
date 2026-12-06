using Bingo.App.ViewModels;

namespace Bingo.Core.Tests;

/// <summary>
/// Pruebas del flujo «Nueva partida»: confirmación del borrado y reinicio del tablero.
/// </summary>
public sealed class NewGameFlowTests
{
    private static (MainViewModel ViewModel, FakeDialogService Dialogs) CreateViewModel()
    {
        var dialogs = new FakeDialogService();
        return (new MainViewModel(dialogs), dialogs);
    }

    /// <summary>Simula el clic en la casilla del número indicado.</summary>
    private static void Mark(MainViewModel viewModel, int number) =>
        viewModel.MarkCellCommand.Execute(viewModel.Cells.Single(cell => cell.Value == number));

    [Fact]
    public void NewGame_WithDrawnNumbers_AsksForConfirmation()
    {
        var (viewModel, dialogs) = CreateViewModel();
        Mark(viewModel, 10);

        viewModel.NewGameCommand.Execute(null);

        Assert.Equal(1, dialogs.ConfirmCalls);
    }

    [Fact]
    public void NewGame_OnEmptyBoard_DoesNotAskForConfirmation()
    {
        var (viewModel, dialogs) = CreateViewModel();

        viewModel.NewGameCommand.Execute(null);

        Assert.Equal(0, dialogs.ConfirmCalls);
        Assert.Contains("Nueva partida", viewModel.StatusMessage);
    }

    [Fact]
    public void NewGame_WhenConfirmationIsDeclined_KeepsBoardUntouched()
    {
        var (viewModel, dialogs) = CreateViewModel();
        Mark(viewModel, 10);
        dialogs.ConfirmResult = false;

        viewModel.NewGameCommand.Execute(null);

        Assert.True(viewModel.HasDrawnNumbers);
        Assert.Equal(10, viewModel.LastNumber);
        Assert.Contains("no se modificó", viewModel.StatusMessage);
    }

    [Fact]
    public void NewGame_WhenConfirmed_ClearsBoard()
    {
        var (viewModel, dialogs) = CreateViewModel();
        Mark(viewModel, 10);
        Mark(viewModel, 11);
        dialogs.ConfirmResult = true;

        viewModel.NewGameCommand.Execute(null);

        Assert.False(viewModel.HasDrawnNumbers);
        Assert.Equal("0 / 75", viewModel.CounterText);
        Assert.Null(viewModel.LastNumber);
        Assert.All(viewModel.Cells, cell => Assert.False(cell.IsDrawn));
        Assert.Contains("Nueva partida", viewModel.StatusMessage);
    }
}
