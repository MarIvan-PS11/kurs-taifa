namespace MiniSharp.Lexer;

using System;

/// <summary>
/// Исключение, возникающее при ошибках лексического анализа.
/// </summary>
#pragma warning disable RCS1194
public sealed class LexerException : Exception
{
    /// <summary>
    /// Инициализирует исключение с сообщением и позицией.
    /// </summary>
    public LexerException(string message, SourcePosition position)
        : base($"{message} (строка {position.Line}, столбец {position.Column})")
    {
    }
}
#pragma warning restore RCS1194