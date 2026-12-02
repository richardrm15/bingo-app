using System.Windows;
using Bingo.App.Services;
using Bingo.App.ViewModels;

namespace Bingo.App;

/// <summary>
/// Punto de entrada de la aplicación. Actúa como raíz de composición: crea los
/// servicios, el ViewModel y la ventana principal (no se usa StartupUri para
/// poder inyectar las dependencias).
/// </summary>
public partial class App : Application
{
    /// <inheritdoc />
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var viewModel = new MainViewModel(new DialogService());
        var window = new MainWindow(viewModel);

        MainWindow = window;
        window.Show();

        // La primera partida se crea preguntando la figura al usuario.
        viewModel.StartFirstGame();
    }
}
