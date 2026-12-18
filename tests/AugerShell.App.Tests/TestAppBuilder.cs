using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(AugerShell.App.Tests.TestAppBuilder))]

namespace AugerShell.App.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
