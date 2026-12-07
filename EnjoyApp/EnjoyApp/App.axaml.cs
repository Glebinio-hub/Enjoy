
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EnjoyApp.ViewModels;
using EnjoyApp.Views;

namespace EnjoyApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    private static Control CreateMobileRoot()
    {
        var mainView = new MainView
        {
            DataContext = new MainViewModel()
        };

        // Border рисует фон по всей площади,
        // включая область Safe Area Padding.
        var root = new Border
        {
            Child = mainView
        };

        // Используем настоящий цвет темы Enjoy.
        // При смене темы ресурс обновится автоматически.
        root.Bind(
            Border.BackgroundProperty,
            root.GetResourceObservable("PageBackgroundBrush"));

        return root;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime activity)
        {
            activity.MainViewFactory = CreateMobileRoot;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = CreateMobileRoot();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
