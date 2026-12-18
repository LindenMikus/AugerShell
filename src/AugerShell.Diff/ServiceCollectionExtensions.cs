using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Diff;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellDiff(this IServiceCollection services)
    {
        return services;
    }
}
