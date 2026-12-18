using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.Git;

/// <summary>Registers this project's services. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellGit(this IServiceCollection services)
    {
        return services;
    }
}
