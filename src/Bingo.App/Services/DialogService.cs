using System.Windows;
using Bingo.App.Views;
using Bingo.Core;

namespace Bingo.App.Services;

/// <summary>
/// Implementación real de <see cref="IDialogService"/> basada en WPF.
/// Es el único punto de la aplicación que conoce <see cref="MessageBox"/> y
/// las ventanas modales, lo que mantiene los ViewModels libres de UI.
/// </summary>
public sealed class DialogService : IDialogService
{
    /// <inheritdoc />
    public bool Confirm(string title, string message, string acceptText = "Sí, continuar")
    {
        var dialog = new ConfirmDialog(title, message, acceptText);
        var owner = Application.Current?.MainWindow;
        if (owner is not null && !ReferenceEquals(owner, dialog))
        {
            dialog.Owner = owner;
        }

        return dialog.ShowDialog() == true;
    }

    /// <inheritdoc />
    public BingoFigure? RequestFigure(BingoFigure current)
    {
        ArgumentNullException.ThrowIfNull(current);

        var dialog = new NewGameDialog(FigureCatalog.All, current);
        var owner = Application.Current?.MainWindow;
        if (owner is not null && !ReferenceEquals(owner, dialog))
        {
            dialog.Owner = owner;
        }

        return dialog.ShowDialog() == true ? dialog.SelectedFigure : null;
    }
}
