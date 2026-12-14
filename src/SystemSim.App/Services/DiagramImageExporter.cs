using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using SystemSim.App.Controls;
using SystemSim.App.Converters;
using SystemSim.App.ViewModels;

namespace SystemSim.App.Services;

/// <summary>
/// Turns the diagram into a PNG image. It draws the boxes and arrows itself instead of
/// copying the screen, so the image holds the whole diagram (not just the part that's
/// visible), at 100% zoom, without the dot grid, hover dots or selection highlight.
/// </summary>
public static class DiagramImageExporter
{
    private const double Margin = 32; // empty space around the diagram, in canvas units
    private const double PixelsPerUnit = 2; // 2x: sharp on high-DPI screens and in slides
    private const double MaxImageSide = 16_000; // pixels; much bigger images may not fit in memory

    // These mirror the box template in SystemView.axaml: change both together.
    private const double BorderThickness = 1.5;
    private const double CornerRadius = 8;
    private const double StripHeight = 5;
    private const double StripCornerRadius = 6;
    private const double IconSize = 32;
    private const double IconNameSpacing = 3;
    private const double NameFontSize = 12;
    private const double NameMaxWidth = 124;
    private static readonly BoxShadows NodeShadow = BoxShadows.Parse("0 1 4 0 #26000000");

    /// <summary>Draws the diagram in the current theme's colors. Returns null for an empty canvas.</summary>
    public static RenderTargetBitmap? Render(DiagramViewModel diagram)
    {
        var components = diagram.Components;
        if (components.Count == 0)
        {
            return null;
        }

        // The rectangle around every box, plus a margin. Arrows run between boxes, so they're inside it too.
        var left = components.Min(component => component.X) - Margin;
        var top = components.Min(component => component.Y) - Margin;
        var width = components.Max(component => component.X) + ComponentNodeViewModel.NodeWidth + Margin - left;
        var height = components.Max(component => component.Y) + ComponentNodeViewModel.NodeHeight + Margin - top;

        // A huge diagram gets fewer pixels per unit rather than failing to export.
        var scale = Math.Min(PixelsPerUnit, MaxImageSide / Math.Max(width, height));
        var pixelSize = new PixelSize((int)Math.Ceiling(width * scale), (int)Math.Ceiling(height * scale));
        var bitmap = new RenderTargetBitmap(pixelSize);

        var arrowBrush = ThemeBrush("ArrowBrush");
        var nodeBackground = ThemeBrush("NodeBackgroundBrush");
        var nameBrush = ThemeBrush("TextPrimaryBrush");

        using (var context = bitmap.CreateDrawingContext())
        {
            context.FillRectangle(ThemeBrush("CanvasBackgroundBrush"), new Rect(0, 0, pixelSize.Width, pixelSize.Height));

            // From here on, draw in canvas units: move the diagram's corner to (0, 0), then scale up.
            using (context.PushTransform(Matrix.CreateTranslation(-left, -top) * Matrix.CreateScale(scale, scale)))
            {
                // Arrows first, so boxes cover their ends, the same order as on screen.
                // No selected brush: a selection isn't part of the design.
                ConnectionsLayer.DrawConnections(context, diagram.Connections, zoom: 1, panX: 0, panY: 0, arrowBrush, selectedBrush: null);

                foreach (var component in components)
                {
                    DrawNode(context, component, nodeBackground, nameBrush);
                }
            }
        }

        return bitmap;
    }

    /// <summary>Writes the image as a PNG file. Throws IOException or UnauthorizedAccessException if it can't.</summary>
    public static async Task SaveAsync(Bitmap bitmap, IStorageFile file)
    {
        // Encode in memory first (quick, and Avalonia bitmaps belong to the UI thread),
        // then write the file asynchronously so the window stays responsive.
        using var png = new MemoryStream();
        bitmap.Save(png, PngBitmapEncoderOptions.Default);
        png.Position = 0;

        await using var output = await file.OpenWriteAsync();
        if (output.CanSeek)
        {
            output.SetLength(0); // when replacing a bigger file, don't leave its end behind
        }

        await png.CopyToAsync(output);
    }

    private static void DrawNode(DrawingContext context, ComponentNodeViewModel node, IBrush background, IBrush nameBrush)
    {
        var categoryBrush = CategoryBrushConverter.GetBrush(node.Category);
        var bounds = new Rect(node.X, node.Y, ComponentNodeViewModel.NodeWidth, ComponentNodeViewModel.NodeHeight);

        // A pen is centered on the shape's edge. Shrinking the shape by half the pen keeps
        // the whole border inside the box, like a XAML Border does.
        var halfBorder = BorderThickness / 2;
        context.DrawRectangle(
            background,
            new Pen(categoryBrush, BorderThickness),
            new RoundedRect(bounds.Deflate(halfBorder), new CornerRadius(CornerRadius - halfBorder)),
            NodeShadow);

        var inside = bounds.Deflate(BorderThickness);
        var strip = new Rect(inside.X, inside.Y, inside.Width, StripHeight);
        context.DrawRectangle(
            categoryBrush,
            null,
            new RoundedRect(strip, new CornerRadius(StripCornerRadius, StripCornerRadius, 0, 0)),
            default);

        var name = new FormattedText(
            node.Name,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold),
            NameFontSize,
            nameBrush)
        {
            MaxTextWidth = NameMaxWidth,
            MaxLineCount = 1,
            Trimming = TextTrimming.CharacterEllipsis,
        };

        // The icon and the name are centered together in the space below the strip.
        var contentHeight = IconSize + IconNameSpacing + name.Height;
        var contentTop = strip.Bottom + (inside.Bottom - strip.Bottom - contentHeight) / 2;

        if (ComponentIconConverter.GetIcon(node.Type) is { } icon)
        {
            // Draw the icon at (0, 0) and move it into place with a transform. A vector icon
            // drawn straight at (x, y) scales x and y along with its size, which puts it outside
            // its own clip area, so nothing shows. On screen every icon sits at (0, 0) inside
            // its Image control, which is why this only matters here.
            using (context.PushTransform(Matrix.CreateTranslation(bounds.Center.X - IconSize / 2, contentTop)))
            {
                context.DrawImage(icon, new Rect(0, 0, IconSize, IconSize));
            }
        }

        context.DrawText(name, new Point(bounds.Center.X - name.Width / 2, contentTop + IconSize + IconNameSpacing));
    }

    private static IBrush ThemeBrush(string key) =>
        Application.Current is { } app
        && app.TryGetResource(key, app.ActualThemeVariant, out var value)
        && value is IBrush brush
            ? brush
            : Brushes.Gray;
}
