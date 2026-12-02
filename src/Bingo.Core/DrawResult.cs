namespace Bingo.Core;

/// <summary>
/// Resultado de intentar cantar (registrar) un número en una partida.
/// </summary>
public enum DrawResult
{
    /// <summary>El número se registró correctamente.</summary>
    Ok = 0,

    /// <summary>El número ya había salido en esta partida.</summary>
    AlreadyDrawn = 1,

    /// <summary>El número está fuera del rango permitido (1 a 75).</summary>
    OutOfRange = 2,
}
