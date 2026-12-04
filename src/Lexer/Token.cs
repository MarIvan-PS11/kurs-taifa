namespace MiniSharp.Lexer;

/// <summary>
/// Неизменяемая структура (record), представляющая единичный токен.
/// </summary>
public record Token(TokenType Type, string Lexeme, int Line, int Column)
{
    /// <summary>Модуль целочисленного литерала.</summary>
    public ulong IntegerMagnitude { get; init; }
}