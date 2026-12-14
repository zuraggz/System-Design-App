using Avalonia;

namespace SystemSim.App;

internal static class Program
{
    // Nothing UI-related may run before StartWithClassicDesktopLifetime:
    // Avalonia isn't initialized yet, and things can break in odd ways.
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    // Kept public and separate because IDE XAML previewers call it too.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
