namespace MiniSharp.Execution;

using System;
using System.Collections.Generic;

using MiniSharp.Ast;
using MiniSharp.Lexer;

/// <summary>
/// Реализации встроенных функций. Связана с BuiltinFunctionRegistry.
/// </summary>
internal static class BuiltinImplementations
{
    private static readonly Dictionary<string, Func<IEnvironment, IReadOnlyList<long>, long>> Implementations = new()
    {
        { Keywords.ReadInt, (env, args) => env.ReadInt() },
        { BuiltinFunctionRegistry.AbsName, (env, args) => checked(Math.Abs(args[0])) },
        { BuiltinFunctionRegistry.SqrName, (env, args) => checked(args[0] * args[0]) },
        { BuiltinFunctionRegistry.MinName, (env, args) => Math.Min(args[0], args[1]) },
        { BuiltinFunctionRegistry.MaxName, (env, args) => Math.Max(args[0], args[1]) },
    };

    /// <summary>
    /// Статический конструктор проверяет двустороннее соответствие:
    /// каждая реализация должна иметь запись в реестре, и каждая запись в реестре должна иметь реализацию.
    /// </summary>
    static BuiltinImplementations()
    {
        foreach (string name in Implementations.Keys)
        {
            if (!BuiltinFunctionRegistry.IsBuiltin(name))
            {
                throw new InvalidOperationException(
                    $"Функция '{name}' реализована, но отсутствует в BuiltinFunctionRegistry.");
            }
        }

        foreach (string name in BuiltinFunctionRegistry.GetAllNames())
        {
            if (!Implementations.ContainsKey(name))
            {
                throw new InvalidOperationException(
                    $"Для встроенной функции '{name}' отсутствует реализация в BuiltinImplementations.");
            }
        }
    }

    /// <summary>
    /// Пытается получить реализацию встроенной функции.
    /// </summary>
    public static bool TryGet(string name, out Func<IEnvironment, IReadOnlyList<long>, long> implementation)
    {
        return Implementations.TryGetValue(name, out implementation!);
    }
}