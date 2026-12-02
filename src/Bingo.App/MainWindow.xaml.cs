using System.Windows;
using System.Windows.Input;
using Bingo.App.ViewModels;

namespace Bingo.App;

/// <summary>
/// Ventana principal. Compone la vista y gestiona el estado de la ventana
/// (arranque maximizado y pantalla completa). El resto de la lógica vive en el
/// ViewModel: aquí no hay nada de negocio.
/// </summary>
public partial class MainWindow : Window
{
    private const string EnterFullScreenGlyph = "\uE740";
    private const string ExitFullScreenGlyph = "\uE73F";

    private bool _isFullScreen;
    private WindowState _stateBeforeFullScreen = WindowState.Maximized;

    /// <summary>Crea la ventana con su ViewModel.</summary>
    public MainWindow(MainViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        DataContext = viewModel;
    }

    /// <summary>
    /// Entra o sale de pantalla completa. Al salir se recupera el estado que tenía
    /// la ventana antes (maximizada normalmente).
    /// </summary>
    public void ToggleFullScreen()
    {
        if (_isFullScreen)
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            WindowState = _stateBeforeFullScreen;
            _isFullScreen = false;
        }
        else
        {
            _stateBeforeFullScreen = WindowState;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            // El paso por Normal obliga a WPF a recalcular el tamaño y cubrir la barra de tareas.
            WindowState = WindowState.Normal;
            WindowState = WindowState.Maximized;
            _isFullScreen = true;
        }

        UpdateFullScreenUi();
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.F11:
                ToggleFullScreen();
                e.Handled = true;
                break;

            case Key.Escape when _isFullScreen:
                ToggleFullScreen();
                e.Handled = true;
                break;
        }

        base.OnPreviewKeyDown(e);
    }

    private void OnToggleFullScreenClick(object sender, RoutedEventArgs e) => ToggleFullScreen();

    private void UpdateFullScreenUi()
    {
        FullScreenGlyph.Text = _isFullScreen ? ExitFullScreenGlyph : EnterFullScreenGlyph;
        FullScreenLabel.Text = _isFullScreen ? "Salir de pantalla completa" : "Pantalla completa";
        FullScreenButton.ToolTip = _isFullScreen
            ? "Salir de pantalla completa (F11 o Esc)"
            : "Pantalla completa (F11)";
    }
}
