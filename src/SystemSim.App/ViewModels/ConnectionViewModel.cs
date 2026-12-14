namespace SystemSim.App.ViewModels;

/// <summary>One arrow: "Source sends requests to Target".</summary>
public sealed class ConnectionViewModel(ComponentNodeViewModel source, ComponentNodeViewModel target)
{
    public ComponentNodeViewModel Source { get; } = source;

    public ComponentNodeViewModel Target { get; } = target;

    public bool IsSelected { get; set; }
}
