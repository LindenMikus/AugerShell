using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Platform.Windows;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellPlatformWindows(this IServiceCollection services)
    {
        return services;
    }
}
