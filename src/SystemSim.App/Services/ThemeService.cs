using Avalonia;
using Avalonia.Styling;

namespace SystemSim.App.Services;

public static class ThemeService
{
    /// <summary>
    /// Switches the whole app to a theme. Every {DynamicResource} color and the Fluent
    /// controls update right away, in every open window.
    /// </summary>
    public static void Apply(AppTheme theme)
    {
        if (Application.Current is not { } app)
        {
            return;
        }

        app.RequestedThemeVariant = theme switch
        {
            AppTheme.Dark => ThemeVariant.Dark,
            // Default = "whatever the operating system uses", and it follows later changes.
            AppTheme.System => ThemeVariant.Default,
            _ => ThemeVariant.Light,
        };
    }
}
