using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Core;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellCore(this IServiceCollection services)
    {
        return services;
    }
}
