namespace Bingo.App.Services;

/// <summary>
/// Abstracción de los diálogos que necesita la interfaz. Permite probar los
/// ViewModels sin mostrar ventanas reales (se inyecta un doble de prueba).
/// </summary>
public interface IDialogService
{
    /// <summary>Pregunta Sí/No al usuario. Devuelve <c>true</c> solo si responde que sí.</summary>
    /// <param name="title">Título y encabezado del diálogo.</param>
    /// <param name="message">Texto que explica la consecuencia de confirmar.</param>
    /// <param name="acceptText">Texto del botón que confirma.</param>
    bool Confirm(string title, string message, string acceptText = "Sí, continuar");
}
