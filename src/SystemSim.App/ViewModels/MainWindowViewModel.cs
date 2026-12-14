using CommunityToolkit.Mvvm.ComponentModel;
using SystemSim.App.Services;
using SystemSim.Core;
using SystemSim.Core.Model;

namespace SystemSim.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(AppSettings settings)
    {
        Settings = settings;
    }

    /// <summary>The saved preferences, loaded once at startup and shared with the Settings window.</summary>
    public AppSettings Settings { get; }

    // Observable because it will change later to show the open file,
    // e.g. "MyDesign.sysim* - System Sim".
    [ObservableProperty]
    public partial string Title { get; set; } = AppInfo.Name;

    public IReadOnlyList<CatalogGroup> CatalogGroups => Catalog.Groups;

    public DiagramViewModel Diagram { get; } = new();
}
