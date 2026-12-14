using System.Text.Json;
using System.Text.Json.Serialization;

namespace SystemSim.App.Services;

/// <summary>
/// The user's preferences, saved as settings.json in the app data folder
/// (on Windows: %APPDATA%\SystemSim). Recent files and window size will go here too.
/// </summary>
public sealed class AppSettings
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Writes "Theme": "Dark" instead of "Theme": 1, so the file is readable.
        Converters = { new JsonStringEnumConverter() },
    };

    public static string FilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SystemSim",
        "settings.json");

    public AppTheme Theme { get; set; } = AppTheme.Light;

    /// <summary>
    /// Reads the saved settings. A missing or broken file gives the defaults: a bad
    /// settings file is never worth a crash. This one read is synchronous on purpose:
    /// it runs before the window opens, so the first frame already has the right theme.
    /// </summary>
    public static AppSettings Load()
    {
        try
        {
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            await File.WriteAllTextAsync(FilePath, JsonSerializer.Serialize(this, JsonOptions));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Losing a preference is better than interrupting the user's work.
        }
    }
}
