using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SystemSim.Core.Model;

namespace SystemSim.App.ViewModels;

/// <summary>
/// The high-level canvas: components, arrows, selection, pan and zoom.
/// Two coordinate systems are used:
/// "world" = canvas units, where components live (they don't change when you zoom);
/// "screen" = pixels inside the canvas area.
/// screen = world * Zoom + Pan.
/// </summary>
public partial class DiagramViewModel : ObservableObject
{
    public const double MinZoom = 0.25;
    public const double MaxZoom = 2.5;
    private const double ZoomStep = 1.2;

    private readonly List<ConnectionViewModel> _connections = [];
    private ComponentNodeViewModel? _selectedComponent;
    private ConnectionViewModel? _selectedConnection;
    private double _viewportWidth;
    private double _viewportHeight;

    public DiagramViewModel()
    {
        Components.CollectionChanged += (_, _) => OnPropertyChanged(nameof(IsEmpty));
    }

    /// <summary>
    /// Raised whenever something the arrows layer draws has changed (a move, a new arrow,
    /// selection, pan, zoom). The view redraws on it instead of watching every property.
    /// </summary>
    public event EventHandler? Changed;

    public ObservableCollection<ComponentNodeViewModel> Components { get; } = [];

    public IReadOnlyList<ConnectionViewModel> Connections => _connections;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ZoomPercent))]
    public partial double Zoom { get; set; } = 1;

    [ObservableProperty]
    public partial double PanX { get; set; }

    [ObservableProperty]
    public partial double PanY { get; set; }

    public string ZoomPercent => $"{Math.Round(Zoom * 100)}%";

    public bool IsEmpty => Components.Count == 0;

    /// <summary>The component an arrow is being dragged from, or null when not connecting.</summary>
    public ComponentNodeViewModel? PendingSource { get; private set; }

    /// <summary>Where the arrow being dragged currently ends (world units).</summary>
    public double PendingEndX { get; private set; }

    public double PendingEndY { get; private set; }

    public ComponentNodeViewModel AddComponent(CatalogEntry entry, double centerX, double centerY)
    {
        var name = Catalog.NewComponentName(entry.Type, Components.Select(component => component.Name));
        var component = new ComponentNodeViewModel(
            entry,
            name,
            centerX - ComponentNodeViewModel.NodeWidth / 2,
            centerY - ComponentNodeViewModel.NodeHeight / 2);

        Components.Add(component);
        SelectComponent(component);
        return component;
    }

    public void MoveComponent(ComponentNodeViewModel component, double x, double y)
    {
        component.X = x;
        component.Y = y;
        RaiseChanged();
    }

    public void StartConnection(ComponentNodeViewModel source, double x, double y)
    {
        PendingSource = source;
        UpdateConnection(x, y);
    }

    public void UpdateConnection(double x, double y)
    {
        PendingEndX = x;
        PendingEndY = y;
        RaiseChanged();
    }

    /// <summary>Ends the arrow being dragged. A null target cancels it.</summary>
    public void FinishConnection(ComponentNodeViewModel? target)
    {
        var source = PendingSource;
        PendingSource = null;

        if (source is not null && target is not null)
        {
            TryConnect(source, target);
        }

        RaiseChanged();
    }

    /// <summary>
    /// Any component may connect to any other (see CLAUDE.md), except to itself or twice
    /// in the same direction: both would be invisible on the canvas.
    /// </summary>
    public bool TryConnect(ComponentNodeViewModel source, ComponentNodeViewModel target)
    {
        if (source == target || _connections.Any(c => c.Source == source && c.Target == target))
        {
            return false;
        }

        _connections.Add(new ConnectionViewModel(source, target));
        RaiseChanged();
        return true;
    }

    public void SelectComponent(ComponentNodeViewModel component)
    {
        ClearSelection();
        component.IsSelected = true;
        _selectedComponent = component;
        RaiseChanged();
    }

    public void SelectConnection(ConnectionViewModel connection)
    {
        ClearSelection();
        connection.IsSelected = true;
        _selectedConnection = connection;
        RaiseChanged();
    }

    public void ClearSelection()
    {
        if (_selectedComponent is not null)
        {
            _selectedComponent.IsSelected = false;
            _selectedComponent = null;
        }

        if (_selectedConnection is not null)
        {
            _selectedConnection.IsSelected = false;
            _selectedConnection = null;
        }

        RaiseChanged();
    }

    /// <summary>Deletes the selected component (with its arrows) or the selected arrow.</summary>
    [RelayCommand]
    private void DeleteSelected()
    {
        if (_selectedComponent is { } component)
        {
            _connections.RemoveAll(c => c.Source == component || c.Target == component);
            Components.Remove(component);
        }
        else if (_selectedConnection is { } connection)
        {
            _connections.Remove(connection);
        }

        _selectedComponent = null;
        _selectedConnection = null;
        RaiseChanged();
    }

    /// <summary>The topmost component at a world point (later-added boxes are drawn on top).</summary>
    public ComponentNodeViewModel? FindComponentAt(double x, double y)
    {
        for (var i = Components.Count - 1; i >= 0; i--)
        {
            if (Components[i].Contains(x, y))
            {
                return Components[i];
            }
        }

        return null;
    }

    /// <summary>The arrow closest to a world point, if one is within maxDistance.</summary>
    public ConnectionViewModel? FindConnectionNear(double x, double y, double maxDistance)
    {
        ConnectionViewModel? closest = null;
        var closestDistance = maxDistance;

        foreach (var connection in _connections)
        {
            var distance = DistanceToSegment(
                x, y,
                connection.Source.CenterX, connection.Source.CenterY,
                connection.Target.CenterX, connection.Target.CenterY);

            if (distance <= closestDistance)
            {
                closest = connection;
                closestDistance = distance;
            }
        }

        return closest;
    }

    public (double X, double Y) ScreenToWorld(double screenX, double screenY) =>
        ((screenX - PanX) / Zoom, (screenY - PanY) / Zoom);

    public void PanBy(double deltaX, double deltaY)
    {
        PanX += deltaX;
        PanY += deltaY;
    }

    /// <summary>Zooms while keeping the world point under (screenX, screenY) in place.</summary>
    public void ZoomAt(double factor, double screenX, double screenY)
    {
        var newZoom = Math.Clamp(Zoom * factor, MinZoom, MaxZoom);
        var (worldX, worldY) = ScreenToWorld(screenX, screenY);

        Zoom = newZoom;
        PanX = screenX - worldX * newZoom;
        PanY = screenY - worldY * newZoom;
    }

    /// <summary>The view reports its size so menu zoom commands can zoom around the center.</summary>
    public void SetViewportSize(double width, double height)
    {
        _viewportWidth = width;
        _viewportHeight = height;
    }

    [RelayCommand]
    private void ZoomIn() => ZoomAt(ZoomStep, _viewportWidth / 2, _viewportHeight / 2);

    [RelayCommand]
    private void ZoomOut() => ZoomAt(1 / ZoomStep, _viewportWidth / 2, _viewportHeight / 2);

    [RelayCommand]
    private void ResetZoom() => ZoomAt(1 / Zoom, _viewportWidth / 2, _viewportHeight / 2);

    partial void OnZoomChanged(double value) => RaiseChanged();

    partial void OnPanXChanged(double value) => RaiseChanged();

    partial void OnPanYChanged(double value) => RaiseChanged();

    private void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);

    private static double DistanceToSegment(double px, double py, double ax, double ay, double bx, double by)
    {
        var dx = bx - ax;
        var dy = by - ay;
        var lengthSquared = dx * dx + dy * dy;

        // How far along the segment the closest point is, from 0 (at A) to 1 (at B).
        var t = lengthSquared == 0 ? 0 : Math.Clamp(((px - ax) * dx + (py - ay) * dy) / lengthSquared, 0, 1);
        var closestX = ax + t * dx;
        var closestY = ay + t * dy;

        return Math.Sqrt((px - closestX) * (px - closestX) + (py - closestY) * (py - closestY));
    }
}
