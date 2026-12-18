using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Platform;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellPlatform(this IServiceCollection services)
    {
        return services;
    }
}
