namespace MiniSharp.Parser;

using System;

using MiniSharp.Lexer;

/// <summary>
/// Исключение, возникающее при ошибках синтаксического анализа.
/// </summary>
#pragma warning disable RCS1194
public sealed class ParserException : Exception
{
    /// <summary>
    /// Инициализирует исключение с сообщением и позицией токена.
    /// </summary>
    public ParserException(string message, Token token)
        : base($"{message} {new SourcePosition(token.Line, token.Column)}")
    {
    }
}
#pragma warning restore RCS1194