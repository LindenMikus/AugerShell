using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Diff.Tests;

public class ServiceRegistrationTests
{
    [Fact]
    public void Registration_returns_the_same_collection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddAugerShellDiff());
    }
}
