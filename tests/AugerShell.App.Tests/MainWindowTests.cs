using AugerShell.App.Features.MainWindow;
using AugerShell.App.Resources;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;

namespace AugerShell.App.Tests;

public class MainWindowTests
{
    [AvaloniaFact]
    public void Window_text_comes_from_the_resource_file()
    {
        var window = new MainWindow();
        window.Show();

        Assert.Equal(Strings.MainWindow_Title, window.Title);
        Assert.Equal(Strings.MainWindow_Title, AutomationProperties.GetName(window));
        var placeholder = window.FindControl<TextBlock>("PlaceholderText");
        Assert.NotNull(placeholder);
        Assert.Equal(Strings.MainWindow_Placeholder, placeholder.Text);
    }

    [Fact]
    public void Resource_strings_are_not_empty()
    {
        Assert.Equal("AugerShell", Strings.AppName);
        Assert.False(string.IsNullOrWhiteSpace(Strings.MainWindow_Placeholder));
    }
}
