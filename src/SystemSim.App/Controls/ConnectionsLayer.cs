using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SystemSim.App.ViewModels;

namespace SystemSim.App.Controls;

/// <summary>
/// Draws every arrow of the diagram, plus the dashed arrow while one is being dragged.
/// One control draws all arrows (instead of one control per arrow): it simply redraws
/// everything whenever the diagram reports a change.
/// </summary>
public sealed class ConnectionsLayer : Control
{
    public static readonly StyledProperty<DiagramViewModel?> DiagramProperty =
        AvaloniaProperty.Register<ConnectionsLayer, DiagramViewModel?>(nameof(Diagram));

    // Both set from XAML to theme colors, so arrows change with light/dark mode.
    public static readonly StyledProperty<IBrush?> ArrowBrushProperty =
        AvaloniaProperty.Register<ConnectionsLayer, IBrush?>(nameof(ArrowBrush));

    // Selected arrows, and the dashed arrow while one is being dragged.
    public static readonly StyledProperty<IBrush?> SelectedArrowBrushProperty =
        AvaloniaProperty.Register<ConnectionsLayer, IBrush?>(nameof(SelectedArrowBrush));

    // Sizes in world units, so arrows scale with zoom like the boxes do.
    private const double LineThickness = 2;
    private const double SelectedLineThickness = 3.5;
    private const double HeadLength = 12;
    private const double HeadHalfWidth = 6;

    static ConnectionsLayer()
    {
        AffectsRender<ConnectionsLayer>(ArrowBrushProperty, SelectedArrowBrushProperty);
    }

    public DiagramViewModel? Diagram
    {
        get => GetValue(DiagramProperty);
        set => SetValue(DiagramProperty, value);
    }

    public IBrush? ArrowBrush
    {
        get => GetValue(ArrowBrushProperty);
        set => SetValue(ArrowBrushProperty, value);
    }

    public IBrush? SelectedArrowBrush
    {
        get => GetValue(SelectedArrowBrushProperty);
        set => SetValue(SelectedArrowBrushProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != DiagramProperty)
        {
            return;
        }

        if (change.OldValue is DiagramViewModel oldDiagram)
        {
            oldDiagram.Changed -= OnDiagramChanged;
        }

        if (change.NewValue is DiagramViewModel newDiagram)
        {
            newDiagram.Changed += OnDiagramChanged;
        }

        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        if (Diagram is not { } diagram || ArrowBrush is not { } normalBrush || SelectedArrowBrush is not { } selectedBrush)
        {
            return;
        }

        DrawConnections(context, diagram.Connections, diagram.Zoom, diagram.PanX, diagram.PanY, normalBrush, selectedBrush);

        if (diagram.PendingSource is { } pending && !pending.Contains(diagram.PendingEndX, diagram.PendingEndY))
        {
            var end = new Point(diagram.PendingEndX, diagram.PendingEndY);
            var start = BorderPoint(pending, end.X, end.Y);
            DrawArrow(context, start, end, diagram.Zoom, diagram.PanX, diagram.PanY, selectedBrush, LineThickness, dashed: true);
        }
    }

    /// <summary>
    /// Draws the arrows. Shared with the PNG export (DiagramImageExporter), so arrows look
    /// the same on screen and in the image: screen = world * zoom + pan.
    /// A null selectedBrush draws selected arrows like the others (the export does this).
    /// </summary>
    internal static void DrawConnections(
        DrawingContext context,
        IEnumerable<ConnectionViewModel> connections,
        double zoom,
        double panX,
        double panY,
        IBrush normalBrush,
        IBrush? selectedBrush)
    {
        foreach (var connection in connections)
        {
            var source = connection.Source;
            var target = connection.Target;

            // Overlapping boxes: there is no visible gap to draw an arrow in.
            if (source.Contains(target.CenterX, target.CenterY))
            {
                continue;
            }

            // Start and end on the box borders, not the centers, so the arrowhead is visible.
            var start = BorderPoint(source, target.CenterX, target.CenterY);
            var end = BorderPoint(target, source.CenterX, source.CenterY);

            if (connection.IsSelected && selectedBrush is not null)
            {
                DrawArrow(context, start, end, zoom, panX, panY, selectedBrush, SelectedLineThickness, dashed: false);
            }
            else
            {
                DrawArrow(context, start, end, zoom, panX, panY, normalBrush, LineThickness, dashed: false);
            }
        }
    }

    private void OnDiagramChanged(object? sender, EventArgs e) => InvalidateVisual();

    /// <summary>Where the line from the box's center toward (towardX, towardY) leaves the box.</summary>
    private static Point BorderPoint(ComponentNodeViewModel node, double towardX, double towardY)
    {
        var dx = towardX - node.CenterX;
        var dy = towardY - node.CenterY;
        var halfWidth = ComponentNodeViewModel.NodeWidth / 2;
        var halfHeight = ComponentNodeViewModel.NodeHeight / 2;

        // Scale the direction until it hits the left/right or the top/bottom side, whichever comes first.
        var scaleX = dx == 0 ? double.PositiveInfinity : halfWidth / Math.Abs(dx);
        var scaleY = dy == 0 ? double.PositiveInfinity : halfHeight / Math.Abs(dy);
        var scale = Math.Min(scaleX, scaleY);

        return new Point(node.CenterX + dx * scale, node.CenterY + dy * scale);
    }

    private static void DrawArrow(
        DrawingContext context,
        Point worldStart,
        Point worldEnd,
        double zoom,
        double panX,
        double panY,
        IBrush brush,
        double thickness,
        bool dashed)
    {
        var start = new Point(worldStart.X * zoom + panX, worldStart.Y * zoom + panY);
        var end = new Point(worldEnd.X * zoom + panX, worldEnd.Y * zoom + panY);

        var dx = end.X - start.X;
        var dy = end.Y - start.Y;
        var length = Math.Sqrt(dx * dx + dy * dy);
        var headLength = HeadLength * zoom;
        if (length < headLength)
        {
            return;
        }

        // Unit vector along the arrow, and the point where the arrowhead's base sits.
        var ux = dx / length;
        var uy = dy / length;
        var baseX = end.X - ux * headLength;
        var baseY = end.Y - uy * headLength;

        var pen = new Pen(brush, thickness * zoom, dashed ? DashStyle.Dash : null);
        context.DrawLine(pen, start, new Point(baseX, baseY));

        // Arrowhead: a triangle with its tip at the end point.
        var halfWidth = HeadHalfWidth * zoom;
        var head = new StreamGeometry();
        using (var geometry = head.Open())
        {
            geometry.BeginFigure(end, isFilled: true);
            geometry.LineTo(new Point(baseX - uy * halfWidth, baseY + ux * halfWidth));
            geometry.LineTo(new Point(baseX + uy * halfWidth, baseY - ux * halfWidth));
            geometry.EndFigure(isClosed: true);
        }

        context.DrawGeometry(brush, null, head);
    }
}
