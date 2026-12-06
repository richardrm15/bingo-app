using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Bingo.App;
using Bingo.App.ViewModels;
using Bingo.App.Views;

namespace Bingo.Core.Tests;

/// <summary>
/// Prueba de humo de la interfaz: carga App.xaml (con los estilos) y MainWindow.xaml en un
/// hilo STA, comprueba que el tablero genera sus 80 casillas, que el clic está cableado, que
/// el panel derecho muestra únicamente el último número a toda altura y que no existen
/// referencias a figuras ni al número anterior. No abre ninguna ventana.
/// </summary>
public sealed class WindowSmokeTests
{
    private static readonly Size ContentSize = new(1244, 750);

    [Fact]
    public void MainWindow_LoadsXamlAndRendersBoardAndLastNumber()
    {
        Exception? failure = null;
        var cellButtons = -1;
        var renderedCells = -1;
        var clickRegisteredNumber = -1;
        var lastNumberCardHeight = -1d;
        var hasPreviousNumberCaption = true;
        var hasFigureCaption = true;
        var lastHighlightVisibility = Visibility.Collapsed;
        var otherHighlightVisibility = Visibility.Visible;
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

                var dialogs = new FakeDialogService();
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
                var lastNumberCard = (FrameworkElement)window.FindName("LastNumberCard");
                window.Content = null;
                content.DataContext = viewModel; // al desacoplar del Window se pierde la herencia
                Layout(content);

                lastNumberCardHeight = lastNumberCard.ActualHeight;
                var textBlocks = FindDescendants<TextBlock>(content);
                hasPreviousNumberCaption = textBlocks
                    .Any(textBlock => string.Equals(textBlock.Text, "NÚMERO ANTERIOR", StringComparison.Ordinal));
                hasFigureCaption = textBlocks
                    .Any(textBlock => textBlock.Text.Contains("FIGURA", StringComparison.OrdinalIgnoreCase));

                var itemsControls = FindDescendants<ItemsControl>(content);
                cellButtons = itemsControls.Count == 0 ? -1 : itemsControls.Max(itemsControl => itemsControl.Items.Count);

                var board = itemsControls.FirstOrDefault(itemsControl => itemsControl.Items.Count == 80);
                if (board is null)
                {
                    return;
                }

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

                // El número recién cantado debe mostrar el realce; los demás, no.
                content.UpdateLayout();
                lastHighlightVisibility = HighlightVisibility(cellButtonList, 47);
                otherHighlightVisibility = HighlightVisibility(cellButtonList, 46);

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
        Assert.True(lastNumberCardHeight > 500, "La tarjeta del último número debe ocupar todo el alto del panel derecho.");
        Assert.False(hasPreviousNumberCaption, "El penúltimo número ya no debe mostrarse en el panel derecho.");
        Assert.False(hasFigureCaption, "Las figuras de juego ya no deben mostrarse en la ventana.");
        Assert.Equal(Visibility.Visible, lastHighlightVisibility);
        Assert.Equal(Visibility.Collapsed, otherHighlightVisibility);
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

    /// <summary>Lee la visibilidad del realce de «último número» en la plantilla de una casilla.</summary>
    private static Visibility HighlightVisibility(List<Button> buttons, int number)
    {
        var button = buttons.FirstOrDefault(candidate => candidate.DataContext is NumberCellViewModel cell && cell.Value == number);
        return button?.Template?.FindName("LastHighlight", button) is Border highlight ? highlight.Visibility : Visibility.Visible;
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
