
namespace Soenneker.Utils.Reflection.Tests;

public class ReflectionUtilTests 
{
    public const string Example = "original";

    [Test]
    public void Cached_constants_are_isolated_from_caller_changes()
    {
        var first = ReflectionUtil.GetConstantsFromType<ReflectionUtilTests>();
        first[nameof(Example)] = "changed";
        var second = ReflectionUtil.GetConstantsFromType(typeof(ReflectionUtilTests));
        if (second[nameof(Example)] != Example)
            throw new System.InvalidOperationException("Caller mutations leaked into the cached constants.");
    }
}
