using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Bingo.App;
using Bingo.App.ViewModels;
using Bingo.App.Views;
using Bingo.Core;

namespace Bingo.Core.Tests;

/// <summary>
/// Prueba de humo de la interfaz: carga App.xaml (con los estilos) y MainWindow.xaml en un
/// hilo STA, comprueba que el tablero genera sus 80 casillas, que el clic está cableado, que
/// la figura se muestra con un único patrón y que cambiar de figura no mueve el diseño.
/// No abre ninguna ventana.
/// </summary>
public sealed class WindowSmokeTests
{
    private static readonly Size ContentSize = new(1244, 750);

    [Fact]
    public void MainWindow_LoadsXamlRendersBoardAndKeepsLayoutStable()
    {
        Exception? failure = null;
        var cellButtons = -1;
        var renderedCells = -1;
        var clickRegisteredNumber = -1;
        var patternPreviews = -1;
        var galleryPreviews = -1;
        var figureCardHeightWithManyForms = -1d;
        var figureCardHeightWithOneForm = -1d;
        var dialogShowsGallery = true;
        var dialogExamplePreviews = -1;
        var lastRingVisibility = Visibility.Collapsed;
        var otherRingVisibility = Visibility.Visible;
        var initialWindowState = WindowState.Normal;
        var fullScreenStyle = WindowStyle.SingleBorderWindow;
        var restoredStyle = WindowStyle.None;
        var labelWhenFullScreen = string.Empty;
        var labelWhenRestored = string.Empty;
        var confirmButtons = -1;
        var confirmAcceptText = string.Empty;
        var confirmMessage = string.Empty;

        var thread = new Thread(() =>
        {
            try
            {
                var application = new Bingo.App.App();
                application.InitializeComponent();

                var dialogs = new FakeDialogService { FigureToReturn = FigureCatalog.Default };
                var viewModel = new MainViewModel(dialogs);
                var window = new MainWindow(viewModel)
                {
                    Width = 1280,
                    Height = 820,
                };

                // Arranque maximizado y alternancia de pantalla completa.
                initialWindowState = window.WindowState;
                var fullScreenLabel = window.FindName("FullScreenLabel") as TextBlock;
                window.ToggleFullScreen();
                fullScreenStyle = window.WindowStyle;
                labelWhenFullScreen = fullScreenLabel?.Text;
                window.ToggleFullScreen();
                restoredStyle = window.WindowStyle;
                labelWhenRestored = fullScreenLabel?.Text;

                var content = (FrameworkElement)window.Content;
                var figureCard = (FrameworkElement)window.FindName("FigureCard");
                window.Content = null;
                content.DataContext = viewModel; // al desacoplar del Window se pierde la herencia
                Layout(content);

                var itemsControls = FindDescendants<ItemsControl>(content);
                cellButtons = itemsControls.Count == 0 ? -1 : itemsControls.Max(itemsControl => itemsControl.Items.Count);

                var board = itemsControls.FirstOrDefault(itemsControl => itemsControl.Items.Count == 80);
                if (board is null)
                {
                    return;
                }

                // La figura se muestra con un único patrón de ejemplo; ya no hay galería.
                patternPreviews = itemsControls.Count(itemsControl => itemsControl.Items.Count == 25);
                galleryPreviews = itemsControls.Count(itemsControl => itemsControl.Items.Count == 12);
                figureCardHeightWithManyForms = figureCard.ActualHeight;

                var cellButtonList = FindDescendants<Button>(board);
                renderedCells = cellButtonList.Count;

                // Simula el clic en la casilla del número 47.
                var targetCell = cellButtonList.FirstOrDefault(
                    button => button.DataContext is NumberCellViewModel cell && cell.Value == 47);

                if (targetCell?.Command is not null)
                {
                    targetCell.Command.Execute(targetCell.CommandParameter);
                    clickRegisteredNumber = viewModel.LastNumber ?? -1;
                }

                // El número recién cantado debe mostrar el aro; los demás, no.
                content.UpdateLayout();
                lastRingVisibility = RingVisibility(cellButtonList, 47);
                otherRingVisibility = RingVisibility(cellButtonList, 46);

                // Cambiar a una figura de un solo patrón no debe mover nada.
                dialogs.ConfirmResult = true;
                dialogs.FigureToReturn = FigureCatalog.FindByKey("cruz");
                viewModel.NewGameCommand.Execute(null);
                Layout(content);
                figureCardHeightWithOneForm = figureCard.ActualHeight;

                // El diálogo de selección muestra un único ejemplo por figura.
                var dialog = new NewGameDialog(FigureCatalog.All, FigureCatalog.Default);
                var dialogContent = (FrameworkElement)dialog.Content;
                dialog.Content = null;
                dialogContent.Measure(new Size(540, 560));
                dialogContent.Arrange(new Rect(0, 0, 540, 560));
                dialogContent.UpdateLayout();

                var dialogItems = FindDescendants<ItemsControl>(dialogContent);
                dialogShowsGallery = dialogItems.Any(itemsControl => itemsControl.Items.Count == 12);
                dialogExamplePreviews = dialogItems.Count(itemsControl => itemsControl.Items.Count == 25);

                // El diálogo de confirmación comparte la estética y tiene dos botones.
                var confirm = new ConfirmDialog("¿Nueva partida?", "Se van a borrar 3 números cantados.", "Sí, borrar");
                confirmAcceptText = (confirm.FindName("AcceptButton") as Button)?.Content as string ?? string.Empty;
                confirmMessage = (confirm.FindName("MessageText") as TextBlock)?.Text ?? string.Empty;
                var confirmContent = (FrameworkElement)confirm.Content;
                confirm.Content = null;
                confirmContent.Measure(new Size(480, 320));
                confirmContent.Arrange(new Rect(0, 0, 480, 320));
                confirmContent.UpdateLayout();
                confirmButtons = FindDescendants<Button>(confirmContent).Count;
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "La ventana no terminó de cargar a tiempo.");
        Assert.Null(failure);
        Assert.Equal(80, cellButtons);
        Assert.Equal(80, renderedCells);
        Assert.Equal(47, clickRegisteredNumber);
        Assert.Equal(1, patternPreviews);
        Assert.Equal(0, galleryPreviews);
        Assert.True(figureCardHeightWithManyForms > 100, "La tarjeta de la figura no se midió.");
        Assert.Equal(figureCardHeightWithManyForms, figureCardHeightWithOneForm, 3);
        Assert.False(dialogShowsGallery);
        Assert.True(dialogExamplePreviews > 0, "El diálogo no dibujó ninguna miniatura de ejemplo.");
        Assert.Equal(Visibility.Visible, lastRingVisibility);
        Assert.Equal(Visibility.Collapsed, otherRingVisibility);
        Assert.Equal(WindowState.Maximized, initialWindowState);
        Assert.Equal(WindowStyle.None, fullScreenStyle);
        Assert.Equal(WindowStyle.SingleBorderWindow, restoredStyle);
        Assert.Equal("Salir de pantalla completa", labelWhenFullScreen);
        Assert.Equal("Pantalla completa", labelWhenRestored);
        Assert.Equal(2, confirmButtons);
        Assert.Equal("Sí, borrar", confirmAcceptText);
        Assert.Contains("3 números cantados", confirmMessage);
    }

    private static void Layout(FrameworkElement element)
    {
        element.Measure(ContentSize);
        element.Arrange(new Rect(new Point(0, 0), ContentSize));
        element.UpdateLayout();
    }

    /// <summary>Lee la visibilidad del aro de «último número» en la plantilla de una casilla.</summary>
    private static Visibility RingVisibility(List<Button> buttons, int number)
    {
        var button = buttons.FirstOrDefault(candidate => candidate.DataContext is NumberCellViewModel cell && cell.Value == number);
        return button?.Template?.FindName("LastRing", button) is Ellipse ring ? ring.Visibility : Visibility.Visible;
    }

    private static List<T> FindDescendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        var found = new List<T>();
        var pending = new Queue<DependencyObject>();
        pending.Enqueue(root);

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            if (current is T match)
            {
                found.Add(match);
            }

            var children = VisualTreeHelper.GetChildrenCount(current);
            for (var index = 0; index < children; index++)
            {
                pending.Enqueue(VisualTreeHelper.GetChild(current, index));
            }
        }

        return found;
    }
}
