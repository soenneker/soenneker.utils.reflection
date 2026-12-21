using System.Collections.Generic;

namespace Soenneker.Utils.Reflection;

// Both overloads share the weak table's canonical dictionary. Callers only receive copies.
internal static class ConstantCache<T>
{
    internal static volatile Dictionary<string, string>? Values;
}
