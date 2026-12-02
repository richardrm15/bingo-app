namespace Bingo.Core;

/// <summary>
/// Catálogo de figuras disponibles al iniciar una partida.
/// </summary>
public static class FigureCatalog
{
    /// <summary>Las figuras que el operador puede elegir, en orden de presentación.</summary>
    public static IReadOnlyList<BingoFigure> All { get; } =
    [
        // La figura habitual: gana cualquier línea de 5 casillas, en cualquier orientación.
        CreateAnyLine(),

        BingoFigure.Create(
            "equis",
            "Equis (X)",
            "Marcar las dos diagonales del cartón.",
            "#...#",
            ".#.#.",
            "..#..",
            ".#.#.",
            "#...#"),

        BingoFigure.Create(
            "cruz",
            "Cruz (+)",
            "Marcar la fila central y la columna central.",
            "..#..",
            "..#..",
            "#####",
            "..#..",
            "..#.."),

        BingoFigure.Create(
            "cuatro-esquinas",
            "Cuatro esquinas",
            "Marcar únicamente las cuatro esquinas del cartón.",
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#"),

        BingoFigure.Create(
            "marco",
            "Marco",
            "Marcar todo el perímetro del cartón.",
            "#####",
            "#...#",
            "#...#",
            "#...#",
            "#####"),

        BingoFigure.Create(
            "letra-t",
            "Letra T",
            "Marcar la fila superior y la columna central.",
            "#####",
            "..#..",
            "..#..",
            "..#..",
            "..#.."),

        BingoFigure.Create(
            "letra-h",
            "Letra H",
            "Marcar las dos columnas laterales y la fila central.",
            "#...#",
            "#...#",
            "#####",
            "#...#",
            "#...#"),

        BingoFigure.Create(
            "letra-l",
            "Letra L",
            "Marcar la columna izquierda y la fila inferior.",
            "#....",
            "#....",
            "#....",
            "#....",
            "#####"),

        BingoFigure.Create(
            "carton-lleno",
            "Cartón lleno",
            "Marcar las 25 casillas del cartón.",
            "#####",
            "#####",
            "#####",
            "#####",
            "#####"),
    ];

    /// <summary>Figura que se propone por defecto al crear una partida.</summary>
    public static BingoFigure Default => All[0];

    /// <summary>Busca una figura por su identificador; devuelve <c>null</c> si no existe.</summary>
    public static BingoFigure? FindByKey(string key) =>
        All.FirstOrDefault(figure => string.Equals(figure.Key, key, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Construye la figura «5 en línea»: 5 filas, 5 columnas y las 2 diagonales.
    /// Todas ellas se generan en bucle para no mantener 12 dibujos a mano.
    /// </summary>
    private static BingoFigure CreateAnyLine()
    {
        var patterns = new List<BingoPattern>(capacity: 12);

        for (var row = 0; row < BingoPattern.RowCount; row++)
        {
            var targetRow = row;
            patterns.Add(BingoPattern.FromCells($"Fila {targetRow + 1}", (r, _) => r == targetRow));
        }

        for (var column = 0; column < BingoPattern.ColumnCount; column++)
        {
            var targetColumn = column;
            patterns.Add(BingoPattern.FromCells($"Columna {targetColumn + 1}", (_, c) => c == targetColumn));
        }

        var downDiagonal = BingoPattern.FromCells("Diagonal ↘", (r, c) => r == c);
        patterns.Add(downDiagonal);
        patterns.Add(BingoPattern.FromCells("Diagonal ↗", (r, c) => r + c == BingoPattern.RowCount - 1));

        // El ejemplo visual de la figura es una diagonal (la más reconocible de las 12 formas).
        return BingoFigure.CreateFromPatterns(
            "linea-5",
            "Línea · 5 en línea",
            "Gana cualquier línea de 5 casillas: fila, columna o diagonal del cartón.",
            patterns,
            downDiagonal);
    }
}
