namespace MiniSharp.Execution;

using System;

/// <summary>
/// Исключение, используемое для немедленного возврата значения из функции.
/// </summary>
#pragma warning disable RCS1194
public sealed class ReturnException : Exception
{
    /// <summary>
    /// Инициализирует исключение с возвращаемым значением.
    /// </summary>
    public ReturnException(long value)
        : base("Возврат из функции")
    {
        Value = value;
    }

    /// <summary>
    /// Возвращаемое значение.
    /// </summary>
    public long Value { get; }
}
#pragma warning restore RCS1194