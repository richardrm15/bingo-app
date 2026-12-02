namespace Bingo.Core;

/// <summary>
/// Patrón de un cartón de bingo (5 x 5): indica qué casillas deben marcarse.
/// Una <see cref="BingoFigure"/> puede estar formada por varios patrones alternativos
/// (por ejemplo «5 en línea», donde gana cualquiera de las 12 líneas del cartón).
/// Es inmutable.
/// </summary>
public sealed class BingoPattern
{
    /// <summary>Filas del patrón.</summary>
    public const int RowCount = 5;

    /// <summary>Columnas del patrón.</summary>
    public const int ColumnCount = 5;

    /// <summary>Número total de casillas del patrón.</summary>
    public const int CellCount = RowCount * ColumnCount;

    private const char MarkedSymbol = '#';
    private const char EmptySymbol = '.';

    private readonly bool[] _cells;

    private BingoPattern(string? label, bool[] cells)
    {
        Label = label;
        _cells = cells;
    }

    /// <summary>Nombre corto del patrón (por ejemplo <c>Fila 3</c> o <c>Diagonal ↘</c>).</summary>
    public string? Label { get; }

    /// <summary>Las 25 casillas del patrón, en orden de fila y luego de columna.</summary>
    public IReadOnlyList<bool> Cells => _cells;

    /// <summary>Cantidad de casillas que hay que marcar.</summary>
    public int MarkedCount => _cells.Count(static isMarked => isMarked);

    /// <summary>Indica si la casilla del patrón debe marcarse.</summary>
    public bool IsMarked(int row, int column) => _cells[(row * ColumnCount) + column];

    /// <summary>
    /// Crea un patrón a partir de su dibujo. Cada fila debe tener <see cref="ColumnCount"/>
    /// caracteres: <c>#</c> para las casillas marcadas y <c>.</c> para el resto.
    /// </summary>
    public static BingoPattern Create(params string[] rows) => Build(null, rows);

    /// <summary>
    /// Crea un patrón etiquetado a partir de su dibujo (la etiqueta se usa como ayuda visual).
    /// </summary>
    public static BingoPattern Create(string? label, string[] rows) => Build(label, rows);

    /// <summary>Crea un patrón a partir de la función que decide qué casillas se marcan.</summary>
    internal static BingoPattern FromCells(string? label, Func<int, int, bool> isMarked)
    {
        ArgumentNullException.ThrowIfNull(isMarked);

        var cells = new bool[CellCount];
        for (var row = 0; row < RowCount; row++)
        {
            for (var column = 0; column < ColumnCount; column++)
            {
                cells[(row * ColumnCount) + column] = isMarked(row, column);
            }
        }

        return new BingoPattern(label, cells);
    }

    private static BingoPattern Build(string? label, string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        if (rows.Length != RowCount)
        {
            throw new ArgumentException($"El patrón debe tener exactamente {RowCount} filas.", nameof(rows));
        }

        var cells = new bool[CellCount];
        for (var row = 0; row < RowCount; row++)
        {
            var line = rows[row] ?? throw new ArgumentException("Las filas del patrón no pueden ser nulas.", nameof(rows));
            if (line.Length != ColumnCount)
            {
                throw new ArgumentException($"La fila {row + 1} debe tener {ColumnCount} caracteres.", nameof(rows));
            }

            for (var column = 0; column < ColumnCount; column++)
            {
                cells[(row * ColumnCount) + column] = line[column] switch
                {
                    MarkedSymbol => true,
                    EmptySymbol => false,
                    var invalid => throw new ArgumentException(
                        $"Carácter no válido '{invalid}' en la fila {row + 1}. Use '{MarkedSymbol}' o '{EmptySymbol}'.",
                        nameof(rows)),
                };
            }
        }

        return new BingoPattern(label, cells);
    }

    /// <inheritdoc />
    public override string ToString() => Label ?? string.Join("/", _cells.Select(static marked => marked ? '#' : '.'));
}
