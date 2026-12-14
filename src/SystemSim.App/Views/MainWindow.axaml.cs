using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;
using SystemSim.App.Services;
using SystemSim.App.ViewModels;

namespace SystemSim.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Opening another window is a view job, so this command lives here rather than in
        // the view model. One command serves both the menu item and the Ctrl+, shortcut.
        var openSettings = new AsyncRelayCommand(OpenSettingsAsync);
        SettingsMenuItem.Command = openSettings;
        KeyBindings.Add(new KeyBinding
        {
            Gesture = new KeyGesture(Key.OemComma, KeyModifiers.Control),
            Command = openSettings,
        });

        ExportPngMenuItem.Command = new AsyncRelayCommand(ExportPngAsync);
    }

    private async Task ExportPngAsync()
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (viewModel.Diagram.IsEmpty)
        {
            await MessageWindow.ShowAsync(this, "Nothing to export", "Your canvas is empty. Drag a component onto it first, then export.");
            return;
        }

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export as PNG",
            SuggestedFileName = "System design.png",
            DefaultExtension = "png",
            FileTypeChoices = [new FilePickerFileType("PNG image") { Patterns = ["*.png"] }],
            ShowOverwritePrompt = true,
        });

        if (file is null)
        {
            return; // the user canceled
        }

        using var image = DiagramImageExporter.Render(viewModel.Diagram);
        if (image is null)
        {
            return;
        }

        try
        {
            await DiagramImageExporter.SaveAsync(image, file);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            await MessageWindow.ShowAsync(this, "Couldn't export", $"The image couldn't be saved: {exception.Message}");
        }
    }

    private async Task OpenSettingsAsync()
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        var dialog = new SettingsWindow { DataContext = new SettingsViewModel(viewModel.Settings) };

        // ShowDialog: the main window can't be used until Settings is closed.
        await dialog.ShowDialog(this);
        await viewModel.Settings.SaveAsync();
    }

    private void OnExitClick(object? sender, RoutedEventArgs e) => Close();
}
