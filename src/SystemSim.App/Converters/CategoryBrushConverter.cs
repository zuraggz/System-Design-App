using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using SystemSim.Core.Model;

namespace SystemSim.App.Converters;

/// <summary>
/// Turns a component category into its accent color. All category colors live here,
/// so Core stays free of UI types and the palette is easy to change in one place.
/// </summary>
public sealed class CategoryBrushConverter : IValueConverter
{
    // Slate 500, not darker: the Clients border must still show on dark-mode boxes.
    private static readonly IBrush Clients = Brush("#64748B"); // slate
    private static readonly IBrush Edge = Brush("#7C3AED"); // violet
    private static readonly IBrush Services = Brush("#0284C7"); // sky blue
    private static readonly IBrush Data = Brush("#059669"); // emerald

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is ComponentCategory category ? GetBrush(category) : Clients;

    /// <summary>For code that draws by hand, like the PNG export.</summary>
    public static IBrush GetBrush(ComponentCategory category) =>
        category switch
        {
            ComponentCategory.Edge => Edge,
            ComponentCategory.Services => Services,
            ComponentCategory.Data => Data,
            _ => Clients,
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static IBrush Brush(string hex) => new ImmutableSolidColorBrush(Color.Parse(hex));
}
