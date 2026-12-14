using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using SystemSim.App.ViewModels;

namespace SystemSim.App.Views;

/// <summary>
/// The high-level canvas. This code-behind only turns mouse input into calls on
/// <see cref="DiagramViewModel"/>; the diagram's state and rules live in the view model.
/// </summary>
public partial class SystemView : UserControl
{
    private const double WheelZoomStep = 1.1;
    private const double ArrowClickTolerance = 6; // screen pixels

    private readonly MatrixTransform _worldTransform = new();
    private DiagramViewModel? _subscribedDiagram;
    private DragMode _mode;
    private ComponentNodeViewModel? _draggedComponent;
    private Point _lastPointer;
    private double _grabOffsetX;
    private double _grabOffsetY;

    public SystemView()
    {
        InitializeComponent();

        ComponentsHost.RenderTransform = _worldTransform;
        Viewport.AddHandler(DragDrop.DragOverEvent, OnDragOver);
        Viewport.AddHandler(DragDrop.DropEvent, OnDrop);
        Viewport.SizeChanged += (_, args) => Diagram?.SetViewportSize(args.NewSize.Width, args.NewSize.Height);
    }

    private enum DragMode
    {
        None,
        Pan,
        MoveComponent,
        Connect,
    }

    private DiagramViewModel? Diagram => DataContext as DiagramViewModel;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_subscribedDiagram is not null)
        {
            _subscribedDiagram.Changed -= OnDiagramChanged;
        }

        _subscribedDiagram = Diagram;
        if (_subscribedDiagram is not null)
        {
            _subscribedDiagram.Changed += OnDiagramChanged;
            _subscribedDiagram.SetViewportSize(Viewport.Bounds.Width, Viewport.Bounds.Height);
        }

        UpdateWorldTransform();
    }

    private void OnDiagramChanged(object? sender, EventArgs e) => UpdateWorldTransform();

    // The boxes are laid out in world units; this transform shows them panned and zoomed.
    // screen = world * Zoom + Pan, the same formula DiagramViewModel uses.
    private void UpdateWorldTransform()
    {
        if (Diagram is { } diagram)
        {
            _worldTransform.Matrix = Matrix.CreateScale(diagram.Zoom, diagram.Zoom)
                                     * Matrix.CreateTranslation(diagram.PanX, diagram.PanY);
        }
    }

    private void OnViewportPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Diagram is not { } diagram)
        {
            return;
        }

        var point = e.GetCurrentPoint(Viewport);
        var (worldX, worldY) = diagram.ScreenToWorld(point.Position.X, point.Position.Y);
        Viewport.Focus(); // so keyboard shortcuts like Delete reach the window

        if (point.Properties.IsMiddleButtonPressed)
        {
            _mode = DragMode.Pan;
        }
        else if (point.Properties.IsLeftButtonPressed)
        {
            var (component, onConnector) = FindComponentUnder(e.Source);

            if (component is not null && onConnector)
            {
                _mode = DragMode.Connect;
                diagram.StartConnection(component, worldX, worldY);
            }
            else if (component is not null)
            {
                _mode = DragMode.MoveComponent;
                _draggedComponent = component;
                // Remember where inside the box it was grabbed, so it doesn't jump to the pointer.
                _grabOffsetX = worldX - component.X;
                _grabOffsetY = worldY - component.Y;
                diagram.SelectComponent(component);
            }
            else if (diagram.FindConnectionNear(worldX, worldY, ArrowClickTolerance / diagram.Zoom) is { } connection)
            {
                diagram.SelectConnection(connection);
                e.Handled = true;
                return;
            }
            else
            {
                diagram.ClearSelection();
                _mode = DragMode.Pan;
            }
        }
        else
        {
            return;
        }

        // Capture: keep receiving move/release events even if the pointer leaves the canvas.
        _lastPointer = point.Position;
        e.Pointer.Capture(Viewport);
        e.Handled = true;
    }

    private void OnViewportPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_mode == DragMode.None || Diagram is not { } diagram)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        var (worldX, worldY) = diagram.ScreenToWorld(position.X, position.Y);

        switch (_mode)
        {
            case DragMode.Pan:
                diagram.PanBy(position.X - _lastPointer.X, position.Y - _lastPointer.Y);
                break;
            case DragMode.MoveComponent when _draggedComponent is not null:
                diagram.MoveComponent(_draggedComponent, worldX - _grabOffsetX, worldY - _grabOffsetY);
                break;
            case DragMode.Connect:
                diagram.UpdateConnection(worldX, worldY);
                break;
        }

        _lastPointer = position;
    }

    private void OnViewportPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_mode == DragMode.Connect && Diagram is { } diagram)
        {
            var position = e.GetPosition(Viewport);
            var (worldX, worldY) = diagram.ScreenToWorld(position.X, position.Y);
            diagram.FinishConnection(diagram.FindComponentAt(worldX, worldY));
        }

        _mode = DragMode.None;
        _draggedComponent = null;
        e.Pointer.Capture(null);
    }

    // E.g. the window lost focus in the middle of a drag: drop any half-drawn arrow.
    private void OnViewportPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (_mode == DragMode.Connect)
        {
            Diagram?.FinishConnection(null);
        }

        _mode = DragMode.None;
        _draggedComponent = null;
    }

    private void OnViewportPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (Diagram is not { } diagram || e.Delta.Y == 0)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        diagram.ZoomAt(e.Delta.Y > 0 ? WheelZoomStep : 1 / WheelZoomStep, position.X, position.Y);
        e.Handled = true;
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = ComponentDragData.IsComponent(e.DataTransfer) ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void OnDrop(object? sender, DragEventArgs e)
    {
        if (Diagram is not { } diagram || ComponentDragData.TryGet(e.DataTransfer) is not { } entry)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        var (worldX, worldY) = diagram.ScreenToWorld(position.X, position.Y);
        diagram.AddComponent(entry, worldX, worldY);
        Viewport.Focus();
    }

    /// <summary>
    /// Walks up from the element that was pressed (e.g. the name text inside a box) to find
    /// which component it belongs to, and whether the press was on its connector dot.
    /// </summary>
    private static (ComponentNodeViewModel? Component, bool OnConnector) FindComponentUnder(object? source)
    {
        var onConnector = false;

        for (var visual = source as Visual; visual is not null; visual = visual.GetVisualParent())
        {
            if (visual.Classes.Contains("connector"))
            {
                onConnector = true;
            }

            if (visual.DataContext is ComponentNodeViewModel component)
            {
                return (component, onConnector);
            }
        }

        return (null, false);
    }
}
