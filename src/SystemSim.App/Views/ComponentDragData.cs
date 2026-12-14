using Avalonia.Input;
using SystemSim.Core.Model;

namespace SystemSim.App.Views;

/// <summary>
/// The data carried while dragging a component from the sidebar to the canvas.
/// Shared by both ends, so the sidebar and the canvas don't need to know about each other.
/// </summary>
internal static class ComponentDragData
{
    // "In-process": the data never leaves this app, so we can pass the catalog entry itself.
    private static readonly DataFormat<CatalogEntry> Format =
        DataFormat.CreateInProcessFormat<CatalogEntry>("SystemSim.CatalogEntry");

    public static DataTransfer Create(CatalogEntry entry)
    {
        var transfer = new DataTransfer();
        transfer.Add(DataTransferItem.Create(Format, entry));
        return transfer;
    }

    public static bool IsComponent(IDataTransfer data) => data.Contains(Format);

    public static CatalogEntry? TryGet(IDataTransfer data) => data.TryGetValue(Format);
}
