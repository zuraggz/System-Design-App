using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SystemSim.App.Services;
using SystemSim.App.ViewModels;
using SystemSim.App.Views;

namespace SystemSim.App;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        // Before any window exists, so the app never flashes the wrong theme.
        var settings = AppSettings.Load();
        ThemeService.Apply(settings.Theme);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // The view model becomes the window's DataContext: every {Binding} in
            // MainWindow.axaml reads its properties from this object.
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(settings),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
