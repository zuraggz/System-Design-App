using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace SystemSim.App.Controls;

/// <summary>The dotted background of the canvas. It moves and scales with pan and zoom.</summary>
public sealed class DotGrid : Control
{
    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<DotGrid, double>(nameof(Zoom), 1);

    public static readonly StyledProperty<double> PanXProperty =
        AvaloniaProperty.Register<DotGrid, double>(nameof(PanX));

    public static readonly StyledProperty<double> PanYProperty =
        AvaloniaProperty.Register<DotGrid, double>(nameof(PanY));

    // Set from XAML to a theme color, so the dots change with light/dark mode.
    public static readonly StyledProperty<IBrush?> DotBrushProperty =
        AvaloniaProperty.Register<DotGrid, IBrush?>(nameof(DotBrush));

    private const double Spacing = 24; // world units between dots
    private const double MinScreenSpacing = 12; // closer than this looks like noise

    static DotGrid()
    {
        // Redraw whenever one of these changes.
        AffectsRender<DotGrid>(ZoomProperty, PanXProperty, PanYProperty, DotBrushProperty);
    }

    public IBrush? DotBrush
    {
        get => GetValue(DotBrushProperty);
        set => SetValue(DotBrushProperty, value);
    }

    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public double PanX
    {
        get => GetValue(PanXProperty);
        set => SetValue(PanXProperty, value);
    }

    public double PanY
    {
        get => GetValue(PanYProperty);
        set => SetValue(PanYProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        if (DotBrush is not { } dotBrush)
        {
            return;
        }

        var spacing = Spacing * Zoom;
        while (spacing < MinScreenSpacing)
        {
            // Zoomed far out: show every 2nd (4th, ...) dot instead.
            spacing *= 2;
        }

        // First dot position on screen: the pan offset, wrapped into one grid cell.
        var startX = Wrap(PanX, spacing);
        var startY = Wrap(PanY, spacing);

        for (var x = startX; x < Bounds.Width; x += spacing)
        {
            for (var y = startY; y < Bounds.Height; y += spacing)
            {
                context.DrawRectangle(dotBrush, null, new Rect(x - 1, y - 1, 2, 2));
            }
        }
    }

    // Like % but never negative, so panning left/up works too.
    private static double Wrap(double value, double size) => ((value % size) + size) % size;
}
