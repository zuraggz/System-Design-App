using SystemSim.Core;

namespace SystemSim.Core.Tests;

public class ArchitectureTests
{
    // CLAUDE.md rule: Core stays plain C# so it can be tested without a UI.
    // This fails the build's tests if any UI framework sneaks into Core.
    [Fact]
    public void Core_does_not_reference_Avalonia()
    {
        var referenced = typeof(AppInfo).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name ?? "");

        Assert.DoesNotContain(referenced, name => name.StartsWith("Avalonia", StringComparison.Ordinal));
    }
}
