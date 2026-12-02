using Bingo.App.ViewModels;
using Bingo.Core;

namespace Bingo.Core.Tests;

/// <summary>
/// Pruebas del flujo «Nueva partida»: confirmación del borrado y selección de figura.
/// </summary>
public sealed class NewGameFlowTests
{
    private static (MainViewModel ViewModel, FakeDialogService Dialogs) CreateStartedViewModel()
    {
        var dialogs = new FakeDialogService { FigureToReturn = FigureCatalog.Default };
        var viewModel = new MainViewModel(dialogs);
        viewModel.StartFirstGame();
        return (viewModel, dialogs);
    }

    /// <summary>Simula el clic en la bola del número indicado.</summary>
    private static void Mark(MainViewModel viewModel, int number) =>
        viewModel.MarkCellCommand.Execute(viewModel.Cells.Single(cell => cell.Value == number));

    [Fact]
    public void StartFirstGame_AsksForFigureAndAppliesIt()
    {
        var dialogs = new FakeDialogService { FigureToReturn = FigureCatalog.FindByKey("cruz") };
        var viewModel = new MainViewModel(dialogs);

        viewModel.StartFirstGame();

        Assert.Equal(1, dialogs.RequestFigureCalls);
        Assert.Equal("Cruz (+)", viewModel.FigureName);
        Assert.Same(FigureCatalog.FindByKey("cruz"), viewModel.CurrentFigure);
        Assert.Contains("Nueva partida creada", viewModel.StatusMessage);
    }

    [Fact]
    public void StartFirstGame_UsesDefaultFigureWhenCancelled()
    {
        var dialogs = new FakeDialogService { FigureToReturn = null };
        var viewModel = new MainViewModel(dialogs);

        viewModel.StartFirstGame();

        Assert.Equal(FigureCatalog.Default, viewModel.CurrentFigure);
    }

    [Fact]
    public void NewGame_WithDrawnNumbers_AsksForConfirmation()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();
        Mark(viewModel, 10);

        viewModel.NewGameCommand.Execute(null);

        Assert.Equal(1, dialogs.ConfirmCalls);
    }

    [Fact]
    public void NewGame_OnEmptyBoard_DoesNotAskForConfirmation()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();

        viewModel.NewGameCommand.Execute(null);

        Assert.Equal(0, dialogs.ConfirmCalls);
    }

    [Fact]
    public void NewGame_WhenConfirmationIsDeclined_KeepsBoardUntouched()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();
        Mark(viewModel, 10);
        dialogs.ConfirmResult = false;

        viewModel.NewGameCommand.Execute(null);

        Assert.True(viewModel.HasDrawnNumbers);
        Assert.Equal(10, viewModel.LastNumber);
        Assert.Equal(1, dialogs.RequestFigureCalls);
        Assert.Contains("no se modificó", viewModel.StatusMessage);
    }

    [Fact]
    public void NewGame_WhenFigureDialogIsCancelled_KeepsBoardUntouched()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();
        Mark(viewModel, 10);
        dialogs.FigureToReturn = null;

        viewModel.NewGameCommand.Execute(null);

        Assert.True(viewModel.HasDrawnNumbers);
        Assert.Contains("no se modificó", viewModel.StatusMessage);
    }

    [Fact]
    public void NewGame_WhenConfirmed_ClearsBoardAndChangesFigure()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();
        Mark(viewModel, 10);
        Mark(viewModel, 11);

        dialogs.ConfirmResult = true;
        dialogs.FigureToReturn = FigureCatalog.FindByKey("letra-h");

        viewModel.NewGameCommand.Execute(null);

        Assert.False(viewModel.HasDrawnNumbers);
        Assert.Equal("0 / 75", viewModel.CounterText);
        Assert.Null(viewModel.LastNumber);
        Assert.Null(viewModel.PreviousNumber);
        Assert.All(viewModel.Cells, cell => Assert.False(cell.IsDrawn));
        Assert.Equal("Letra H", viewModel.FigureName);
        Assert.Contains("Letra H", viewModel.StatusMessage);
    }

    [Fact]
    public void NewGame_OffersCurrentFigureAsPreselection()
    {
        var (viewModel, dialogs) = CreateStartedViewModel();
        var current = viewModel.CurrentFigure;

        viewModel.NewGameCommand.Execute(null);

        Assert.Same(current, dialogs.LastRequestedCurrentFigure);
    }
}
