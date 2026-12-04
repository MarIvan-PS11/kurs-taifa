namespace MiniSharp.Execution;

using System;

using MiniSharp.Lexer;

/// <summary>
/// Исключение, возникающее во время выполнения программы.
/// </summary>
#pragma warning disable RCS1194
public sealed class InterpreterException : Exception
{
    /// <summary>
    /// Инициализирует исключение с сообщением (используется для ошибок ввода-вывода, где нет позиции в коде).
    /// </summary>
    public InterpreterException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует исключение с сообщением и позицией в исходном коде.
    /// </summary>
    public InterpreterException(string message, SourcePosition position, Exception? innerException = null)
        : base($"{message} {position}", innerException)
    {
    }
}
#pragma warning restore RCS1194