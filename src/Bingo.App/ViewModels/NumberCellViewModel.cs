using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingo.App.ViewModels;

/// <summary>
/// ViewModel de una casilla del tablero de control.
/// </summary>
public sealed partial class NumberCellViewModel : ObservableObject
{
    /// <summary>Crea una casilla para el número indicado.</summary>
    /// <param name="value">Número que representa la casilla.</param>
    /// <param name="isPlaceholder">
    /// <c>true</c> para las casillas sobrantes de la cuadrícula de 8 x 10
    /// cuando el número queda fuera del rango de la partida.
    /// </param>
    public NumberCellViewModel(int value, bool isPlaceholder = false)
    {
        Value = value;
        IsPlaceholder = isPlaceholder;
        DisplayText = isPlaceholder ? string.Empty : value.ToString(CultureInfo.CurrentCulture);
    }

    /// <summary>Número que representa la casilla.</summary>
    public int Value { get; }

    /// <summary>Indica que la casilla no corresponde a ningún número jugable.</summary>
    public bool IsPlaceholder { get; }

    /// <summary>Texto que se muestra en la casilla.</summary>
    public string DisplayText { get; }

    /// <summary>Indica si el número ya fue cantado.</summary>
    [ObservableProperty]
    private bool _isDrawn;

    /// <summary>Indica si es el último número cantado (se resalta).</summary>
    [ObservableProperty]
    private bool _isLast;

    /// <summary>Posición en que salió el número; <c>null</c> si todavía no salió.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Description))]
    private int? _drawOrder;

    /// <summary>Texto de ayuda (tooltip y lectores de pantalla).</summary>
    public string Description => IsPlaceholder
        ? "Casilla no utilizada"
        : DrawOrder is int order
            ? $"Número {Value} · salió en la posición {order}"
            : $"Número {Value} · sin cantar";
}
