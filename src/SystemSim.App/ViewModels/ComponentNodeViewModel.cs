using CommunityToolkit.Mvvm.ComponentModel;
using SystemSim.Core.Model;

namespace SystemSim.App.ViewModels;

/// <summary>One component box on the canvas.</summary>
public partial class ComponentNodeViewModel : ObservableObject
{
    // Every box has the same size, which keeps hit-testing and arrow math simple.
    public const double NodeWidth = 140;
    public const double NodeHeight = 76;

    public ComponentNodeViewModel(CatalogEntry entry, string name, double x, double y)
    {
        Entry = entry;
        Name = name;
        X = x;
        Y = y;
    }

    public CatalogEntry Entry { get; }

    // The view turns this into the icon (see ComponentIconConverter).
    public ComponentType Type => Entry.Type;

    public ComponentCategory Category => Entry.Category;

    [ObservableProperty]
    public partial string Name { get; set; }

    /// <summary>Top-left corner, in canvas (world) units.</summary>
    [ObservableProperty]
    public partial double X { get; set; }

    [ObservableProperty]
    public partial double Y { get; set; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public double CenterX => X + NodeWidth / 2;

    public double CenterY => Y + NodeHeight / 2;

    public bool Contains(double x, double y) =>
        x >= X && x <= X + NodeWidth && y >= Y && y <= Y + NodeHeight;
}
