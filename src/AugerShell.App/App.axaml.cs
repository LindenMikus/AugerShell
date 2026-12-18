using AugerShell.App.Features.MainWindow;
using AugerShell.Core;
using AugerShell.Diff;
using AugerShell.Git;
using AugerShell.Platform;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;

namespace AugerShell.App;

public partial class App : Application
{
    public IServiceProvider Services { get; private set; } = null!;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        Services = ConfigureServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = Services.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static ServiceProvider ConfigureServices() =>
        new ServiceCollection()
            .AddAugerShellGit()
            .AddAugerShellDiff()
            .AddAugerShellPlatform()
            .AddAugerShellCore()
            .AddAugerShellApp()
            .BuildServiceProvider();
}
