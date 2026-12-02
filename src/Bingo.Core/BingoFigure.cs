namespace Bingo.Core;

/// <summary>
/// Figura de bingo: una o varias formas con las que se gana la partida.
///
/// La mayoría de las figuras tienen un único patrón («Cruz», «Marco», ...), pero otras
/// admiten varias alternativas: en «Línea · 5 en línea» gana cualquiera de las 12 líneas
/// del cartón (5 filas, 5 columnas y 2 diagonales). Es inmutable.
/// </summary>
public sealed class BingoFigure
{
    private readonly BingoPattern[] _patterns;

    private BingoFigure(string key, string name, string description, BingoPattern[] patterns, BingoPattern examplePattern)
    {
        Key = key;
        Name = name;
        Description = description;
        _patterns = patterns;
        ExamplePattern = examplePattern;
    }

    /// <summary>Identificador estable de la figura (por ejemplo <c>cruz</c>).</summary>
    public string Key { get; }

    /// <summary>Nombre visible para el usuario.</summary>
    public string Name { get; }

    /// <summary>Descripción breve de cómo se juega la figura.</summary>
    public string Description { get; }

    /// <summary>Patrones válidos: la figura se completa con cualquiera de ellos.</summary>
    public IReadOnlyList<BingoPattern> Patterns => _patterns;

    /// <summary>
    /// Patrón representativo de la figura: el que se muestra como ejemplo visual
    /// (por defecto el primero). Para «5 en línea» es una diagonal.
    /// </summary>
    public BingoPattern ExamplePattern { get; }

    /// <summary>Indica si la figura tiene una única forma de completarse.</summary>
    public bool IsSinglePattern => _patterns.Length == 1;

    /// <summary>Crea una figura con un único patrón a partir de su dibujo.</summary>
    public static BingoFigure Create(string key, string name, string description, params string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return CreateFromPatterns(key, name, description, [BingoPattern.Create(rows)]);
    }

    /// <summary>Crea una figura con uno o varios patrones válidos.</summary>
    /// <param name="examplePattern">
    /// Patrón que se mostrará como ejemplo visual (una miniatura). Debe ser uno de
    /// <paramref name="patterns"/>; si se omite, se usa el primero.
    /// </param>
    public static BingoFigure CreateFromPatterns(
        string key,
        string name,
        string description,
        IReadOnlyList<BingoPattern> patterns,
        BingoPattern? examplePattern = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(patterns);

        if (patterns.Count == 0)
        {
            throw new ArgumentException("La figura necesita al menos un patrón.", nameof(patterns));
        }

        var copied = new BingoPattern[patterns.Count];
        for (var index = 0; index < patterns.Count; index++)
        {
            copied[index] = patterns[index] ??
                throw new ArgumentException("Los patrones de la figura no pueden ser nulos.", nameof(patterns));
        }

        if (examplePattern is not null && !copied.Any(pattern => ReferenceEquals(pattern, examplePattern)))
        {
            throw new ArgumentException(
                "El patrón de ejemplo debe ser uno de los patrones de la figura.",
                nameof(examplePattern));
        }

        return new BingoFigure(
            key.Trim(),
            name.Trim(),
            description.Trim(),
            copied,
            examplePattern ?? copied[0]);
    }

    /// <inheritdoc />
    public override string ToString() => Name;
}
