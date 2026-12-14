using SystemSim.App.Services;

namespace SystemSim.App.ViewModels;

/// <summary>One choice in the Settings theme list: the value, and the text shown for it.</summary>
public sealed record ThemeOption(AppTheme Value, string Label);
