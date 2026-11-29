namespace MiniSharp.Execution;

/// <summary>
/// Интерфейс окружения для ввода-вывода.
/// </summary>
public interface IEnvironment
{
    /// <summary>
    /// Выводит значение в стандартный поток вывода.
    /// </summary>
    void Print(long value);

    /// <summary>
    /// Считывает целое число из стандартного потока ввода.
    /// </summary>
    long ReadInt();
}