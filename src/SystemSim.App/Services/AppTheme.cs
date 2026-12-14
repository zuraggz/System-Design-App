namespace SystemSim.App.Services;

/// <summary>The theme picked in Settings.</summary>
public enum AppTheme
{
    Light,
    Dark,

    /// <summary>Follows the operating system's light/dark setting, even when it changes later.</summary>
    System,
}
