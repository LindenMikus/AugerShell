using AugerShell.App.Features.MainWindow;
using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.App;

/// <summary>Registers windows and view models. Features add their registrations here.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAugerShellApp(this IServiceCollection services)
    {
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient(sp => new MainWindow
        {
            DataContext = sp.GetRequiredService<MainWindowViewModel>(),
        });
        return services;
    }
}
