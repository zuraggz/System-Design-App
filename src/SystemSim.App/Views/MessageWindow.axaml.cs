using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SystemSim.App.Views;

public partial class MessageWindow : Window
{
    public MessageWindow()
    {
        InitializeComponent();
    }

    /// <summary>Shows a message over the owner window and waits until it's closed.</summary>
    public static Task ShowAsync(Window owner, string title, string message)
    {
        var window = new MessageWindow { Title = title };
        window.MessageText.Text = message;
        return window.ShowDialog(owner);
    }

    private void OnOkClick(object? sender, RoutedEventArgs e) => Close();
}
