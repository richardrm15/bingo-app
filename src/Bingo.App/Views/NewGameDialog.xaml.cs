using System.Windows;
using Bingo.Core;

namespace Bingo.App.Views;

/// <summary>
/// Ventana modal que pregunta qué figura se va a jugar.
/// Solo gestiona la selección; la decisión de qué hacer con ella queda en el ViewModel.
/// </summary>
public partial class NewGameDialog : Window
{
    /// <summary>Crea el diálogo con el catálogo de figuras y la figura preseleccionada.</summary>
    public NewGameDialog(IReadOnlyList<BingoFigure> figures, BingoFigure preselected)
    {
        ArgumentNullException.ThrowIfNull(figures);
        ArgumentNullException.ThrowIfNull(preselected);

        InitializeComponent();

        FigureList.ItemsSource = figures;
        FigureList.SelectedItem =
            figures.FirstOrDefault(figure => figure.Key == preselected.Key) ?? figures.FirstOrDefault();
    }

    /// <summary>Figura elegida por el usuario; <c>null</c> mientras no haya selección.</summary>
    public BingoFigure? SelectedFigure => FigureList.SelectedItem as BingoFigure;

    private void OnAcceptClick(object sender, RoutedEventArgs e)
    {
        if (SelectedFigure is null)
        {
            return;
        }

        DialogResult = true;
    }

    private void OnCancelClick(object sender, RoutedEventArgs e) => DialogResult = false;
}
