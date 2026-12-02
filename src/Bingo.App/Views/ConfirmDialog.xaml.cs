using System.Windows;

namespace Bingo.App.Views;

/// <summary>
/// Diálogo modal de confirmación con la misma estética que el resto de la aplicación
/// (sustituye al <c>MessageBox</c> del sistema). Por seguridad, «Cancelar» es el botón
/// por defecto: pulsar <c>Enter</c> no borra nada.
/// </summary>
public partial class ConfirmDialog : Window
{
    /// <summary>Crea el diálogo.</summary>
    /// <param name="title">Título de la ventana y encabezado del mensaje.</param>
    /// <param name="message">Texto que explica qué va a pasar.</param>
    /// <param name="acceptText">Texto del botón que confirma.</param>
    public ConfirmDialog(string title, string message, string acceptText = "Sí, continuar")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentException.ThrowIfNullOrWhiteSpace(acceptText);

        InitializeComponent();

        Title = title;
        HeadingText.Text = title;
        MessageText.Text = message;
        AcceptButton.Content = acceptText;
    }

    private void OnAcceptClick(object sender, RoutedEventArgs e) => DialogResult = true;

    private void OnCancelClick(object sender, RoutedEventArgs e) => DialogResult = false;
}
