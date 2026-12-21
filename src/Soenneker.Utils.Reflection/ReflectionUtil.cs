using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Reflection;

namespace Soenneker.Utils.Reflection;

/// <summary>
/// Represents the reflection util.
/// </summary>
public static class ReflectionUtil
{
    private static readonly ConditionalWeakTable<Type, Dictionary<string, string>> _constantCache = new();

    /// <summary>
    /// Retrieves a dictionary containing the names and values of all public constant fields
    /// available on the specified generic type <typeparamref name="T"/>, including inherited public fields.
    /// </summary>
    /// <typeparam name="T">The type to extract constant fields from.</typeparam>
    /// <returns>
    /// A dictionary where the keys are the names of the constant fields and the values are their corresponding string values.
    /// </returns>
    /// <remarks>
    /// Only public, static, and literal constant fields of type <see cref="string"/> are included in the result.
    /// </remarks>
    public static Dictionary<string, string> GetConstantsFromType<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>()
    {
        Dictionary<string, string>? constants = ConstantCache<T>.Values;
        if (constants is null)
        {
            constants = GetCachedConstants(typeof(T));
            ConstantCache<T>.Values = constants;
        }

        return new Dictionary<string, string>(constants);
    }

    /// <summary>
    /// Retrieves a dictionary containing the names and values of all public constant fields
    /// available on the specified type, including inherited public fields.
    /// </summary>
    /// <param name="type">The type to extract constant fields from.</param>
    /// <returns>
    /// A dictionary where the keys are the names of the constant fields and the values are their corresponding string values.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is <c>null</c>.</exception>
    /// <remarks>
    /// Only public, static, and literal constant fields of type <see cref="string"/> are included in the result.
    /// </remarks>
    public static Dictionary<string, string> GetConstantsFromType([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type type)
    {
        return new Dictionary<string, string>(GetCachedConstants(type));
    }

    /// <summary>
    /// Retrieves a dictionary containing the names and values of all public constant fields
    /// available on the specified type, including inherited public fields.
    /// </summary>
    /// <param name="type">The type to extract constant fields from.</param>
    /// <returns>
    /// A dictionary where the keys are the names of the constant fields and the values are their corresponding string values.
    /// </returns>
    /// <remarks>
    /// This method performs the core extraction logic. It only includes public, static, literal constants
    /// of type <see cref="string"/>. Fields that are not constants or are not of type <see cref="string"/> are ignored.
    /// </remarks>
    private static Dictionary<string, string> GetCachedConstants([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (!_constantCache.TryGetValue(type, out Dictionary<string, string>? constants))
            constants = CacheConstants(type);

        // Each caller owns a mutable copy.
        return constants;
    }

    private static Dictionary<string, string> CacheConstants([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type type)
    {
        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);
        // A dictionary's initial buckets already cover up to three entries.
        int capacity = 0;
        if (fields.Length > 3)
        {
            foreach (FieldInfo field in fields)
            {
                if (field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string))
                    capacity++;
            }
        }

        var values = new Dictionary<string, string>(capacity);

        foreach (FieldInfo field in fields)
        {
            if (!field.IsLiteral || field.IsInitOnly || field.FieldType != typeof(string) || field.GetRawConstantValue() is not string value)
                continue;

            values.Add(field.Name, value);
        }

        return _constantCache.GetOrAdd(type, values);
    }
}
