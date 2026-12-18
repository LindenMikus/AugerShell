using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Platform.Mac;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellPlatformMac(this IServiceCollection services)
    {
        return services;
    }
}
