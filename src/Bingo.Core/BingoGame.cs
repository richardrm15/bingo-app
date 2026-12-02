namespace Bingo.Core;

/// <summary>
/// Estado de una partida de bingo de 75 números.
/// Contiene exclusivamente reglas de negocio: no depende de ninguna interfaz de usuario,
/// lo que permite probarla de forma aislada.
/// </summary>
public sealed class BingoGame
{
    /// <summary>Número mínimo cantable.</summary>
    public const int MinNumber = 1;

    /// <summary>Número máximo cantable.</summary>
    public const int MaxNumber = 75;

    /// <summary>Filas del tablero de control.</summary>
    public const int BoardRows = 8;

    /// <summary>Columnas del tablero de control.</summary>
    public const int BoardColumns = 10;

    /// <summary>Casillas totales del tablero de control (8 x 10).</summary>
    public const int BoardCellCount = BoardRows * BoardColumns;

    private readonly HashSet<int> _drawnNumbers = [];
    private readonly List<int> _drawOrder = [];

    /// <summary>Crea una partida nueva con la figura indicada y el tablero vacío.</summary>
    public BingoGame(BingoFigure figure)
    {
        ArgumentNullException.ThrowIfNull(figure);
        Figure = figure;
    }

    /// <summary>Cantidad de números distintos que pueden salir (75).</summary>
    public static int NumberCount => MaxNumber - MinNumber + 1;

    /// <summary>Figura que se está jugando en esta partida.</summary>
    public BingoFigure Figure { get; private set; }

    /// <summary>Cantidad de números cantados hasta el momento.</summary>
    public int DrawnCount => _drawOrder.Count;

    /// <summary>Números cantados, en el orden en que salieron.</summary>
    public IReadOnlyList<int> DrawOrder => _drawOrder;

    /// <summary>Indica si ya salieron todos los números de la partida.</summary>
    public bool IsFinished => DrawnCount == NumberCount;

    /// <summary>Indica si <paramref name="number"/> está dentro del rango válido.</summary>
    public static bool IsValidNumber(int number) => number is >= MinNumber and <= MaxNumber;

    /// <summary>
    /// Canta un número. Devuelve <see cref="DrawResult.Ok"/> cuando se registra,
    /// <see cref="DrawResult.AlreadyDrawn"/> si ya había salido y
    /// <see cref="DrawResult.OutOfRange"/> si no está entre 1 y 75.
    /// </summary>
    public DrawResult TryDraw(int number)
    {
        if (!IsValidNumber(number))
        {
            return DrawResult.OutOfRange;
        }

        if (!_drawnNumbers.Add(number))
        {
            return DrawResult.AlreadyDrawn;
        }

        _drawOrder.Add(number);
        return DrawResult.Ok;
    }

    /// <summary>Deshace el último número cantado.</summary>
    /// <param name="number">Número que se quitó del tablero.</param>
    /// <returns><c>true</c> si había algún número que deshacer.</returns>
    public bool TryUndo(out int number)
    {
        if (_drawOrder.Count == 0)
        {
            number = 0;
            return false;
        }

        number = _drawOrder[^1];
        _drawOrder.RemoveAt(_drawOrder.Count - 1);
        _drawnNumbers.Remove(number);
        return true;
    }

    /// <summary>Indica si el número ya fue cantado.</summary>
    public bool IsDrawn(int number) => _drawnNumbers.Contains(number);

    /// <summary>
    /// Devuelve los últimos números cantados, empezando por el más reciente.
    /// </summary>
    public IReadOnlyList<int> GetLastDrawn(int count)
    {
        if (count <= 0)
        {
            return [];
        }

        var take = Math.Min(count, _drawOrder.Count);
        var result = new List<int>(take);
        for (var index = _drawOrder.Count - 1; index >= _drawOrder.Count - take; index--)
        {
            result.Add(_drawOrder[index]);
        }

        return result;
    }

    /// <summary>Borra todos los números cantados y establece la figura indicada.</summary>
    public void Reset(BingoFigure figure)
    {
        ArgumentNullException.ThrowIfNull(figure);
        _drawnNumbers.Clear();
        _drawOrder.Clear();
        Figure = figure;
    }
}
