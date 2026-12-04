namespace MiniSharp.Lexer;

/// <summary>
/// Представляет позицию в исходном коде (строка и столбец).
/// </summary>
public record SourcePosition(int Line, int Column)
{
    /// <inheritdoc />
    public override string ToString() => $"(строка {Line}, столбец {Column})";
}