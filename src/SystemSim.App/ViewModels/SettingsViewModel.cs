using CommunityToolkit.Mvvm.ComponentModel;
using SystemSim.App.Services;

namespace SystemSim.App.ViewModels;

/// <summary>The Settings window. Changes apply right away; the window's owner saves them on close.</summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly AppSettings _settings;

    public SettingsViewModel(AppSettings settings)
    {
        _settings = settings;
        // A value that isn't in the list (e.g. from a hand-edited settings file) shows as Light.
        SelectedTheme = ThemeOptions.FirstOrDefault(option => option.Value == settings.Theme) ?? ThemeOptions[0];
    }

    public IReadOnlyList<ThemeOption> ThemeOptions { get; } =
    [
        new(AppTheme.Light, "Light"),
        new(AppTheme.Dark, "Dark"),
        new(AppTheme.System, "Match system"),
    ];

    [ObservableProperty]
    public partial ThemeOption SelectedTheme { get; set; }

    // Applied as soon as it's picked, so you can see the result before closing the window.
    partial void OnSelectedThemeChanged(ThemeOption value)
    {
        _settings.Theme = value.Value;
        ThemeService.Apply(value.Value);
    }
}
