using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using SystemSim.Core.Model;

namespace SystemSim.App.Views;

public partial class Sidebar : UserControl
{
    public Sidebar()
    {
        InitializeComponent();
    }

    private async void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        // Everything inside a sidebar item (icon, label, border) has the CatalogEntry as its
        // DataContext, so this tells us which item was pressed. Headers and empty space don't.
        if ((e.Source as StyledElement)?.DataContext is not CatalogEntry entry)
        {
            return;
        }

        // Starts a real drag-and-drop; the canvas (SystemView) handles the drop.
        await DragDrop.DoDragDropAsync(e, ComponentDragData.Create(entry), DragDropEffects.Copy);
    }
}
