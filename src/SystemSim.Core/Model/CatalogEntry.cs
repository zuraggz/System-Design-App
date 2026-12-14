namespace SystemSim.Core.Model;

/// <summary>
/// Everything the app knows about one kind of component. Its icon isn't here: icons are
/// drawings, which belong to the UI (SystemSim.App/Assets/Icons.axaml, found by Type).
/// </summary>
/// <param name="Description">One sentence for beginners, shown as a tooltip.</param>
public sealed record CatalogEntry(
    ComponentType Type,
    string Label,
    ComponentCategory Category,
    string Description);
