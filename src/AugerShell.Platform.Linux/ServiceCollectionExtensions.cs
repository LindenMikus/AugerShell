using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Platform.Linux;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellPlatformLinux(this IServiceCollection services)
    {
        return services;
    }
}
