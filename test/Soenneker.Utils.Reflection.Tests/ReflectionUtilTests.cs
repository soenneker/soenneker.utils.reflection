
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

    [Test]
    public void Concurrent_generic_reads_return_independent_snapshots()
    {
        System.Threading.Tasks.Parallel.For(0, 128, i =>
        {
            var values = i % 2 == 0
                ? ReflectionUtil.GetConstantsFromType<System.StringComparison>()
                : ReflectionUtil.GetConstantsFromType(typeof(System.StringComparison));
            values.Add("temporary", "value");
        });

        if (ReflectionUtil.GetConstantsFromType<System.StringComparison>().Count != 0)
            throw new System.InvalidOperationException("Empty snapshots must not share mutations.");
    }
}
