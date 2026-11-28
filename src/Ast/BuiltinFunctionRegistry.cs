namespace MiniSharp.Ast;

using System.Collections.Generic;

/// <summary>
/// Единый реестр встроенных функций, содержащий их имена и арность.
/// Является единственным источником истины для синтаксического анализатора и интерпретатора.
/// </summary>
public static class BuiltinFunctionRegistry
{
    /// <summary>
    /// Имена встроенных функций как константы для предотвращения дублирования строковых литералов.
    /// </summary>
    public const string ReadIntName = "readInt";
    public const string AbsName = "abs";
    public const string SqrName = "sqr";
    public const string MinName = "min";
    public const string MaxName = "max";

    private static readonly Dictionary<string, int> Functions = new()
    {
        { ReadIntName, 0 },
        { AbsName, 1 },
        { SqrName, 1 },
        { MinName, 2 },
        { MaxName, 2 },
    };

    /// <summary>
    /// Пытается получить арность встроенной функции по её имени.
    /// </summary>
    public static bool TryGet(string name, out int arity)
    {
        return Functions.TryGetValue(name, out arity);
    }

    /// <summary>
    /// Проверяет, является ли имя встроенной функцией.
    /// </summary>
    public static bool IsBuiltin(string name)
    {
        return Functions.ContainsKey(name);
    }

    /// <summary>
    /// Возвращает имена всех зарегистрированных встроенных функций.
    /// </summary>
    public static IEnumerable<string> GetAllNames()
    {
        return Functions.Keys;
    }
}