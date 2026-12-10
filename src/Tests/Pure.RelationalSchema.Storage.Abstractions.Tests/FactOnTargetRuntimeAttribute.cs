using System.Reflection;
using System.Runtime.Versioning;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests;

/// <summary>
/// A fact about the runtime of the framework the tests are built for. It is skipped
/// when the tests have rolled forward to a later runtime, whose types are not the
/// ones the package was compiled against.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class FactOnTargetRuntimeAttribute : FactAttribute
{
    public FactOnTargetRuntimeAttribute()
    {
        Version target = new FrameworkName(
            typeof(FactOnTargetRuntimeAttribute)
                .Assembly.GetCustomAttribute<TargetFrameworkAttribute>()!
                .FrameworkName
        ).Version;
        if (target.Major != Environment.Version.Major)
        {
            Skip = $"Built for .NET {target.Major}, runs on .NET {Environment.Version}.";
        }
    }
}
