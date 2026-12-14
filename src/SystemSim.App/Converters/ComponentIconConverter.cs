using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using SystemSim.Core.Model;

namespace SystemSim.App.Converters;

/// <summary>
/// Turns a component type into its icon. The icons are vector drawings in
/// Assets/Icons.axaml, keyed "Icon.{type}" (e.g. "Icon.LoadBalancer"), so Core only
/// knows the type and never needs Avalonia's image classes.
/// </summary>
public sealed class ComponentIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is ComponentType type ? GetIcon(type) : null;

    /// <summary>The icon, or null if it's missing (an empty space is better than a crash).</summary>
    public static IImage? GetIcon(ComponentType type) =>
        Application.Current is { } app
        && app.TryGetResource($"Icon.{type}", app.ActualThemeVariant, out var icon)
            ? icon as IImage
            : null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
