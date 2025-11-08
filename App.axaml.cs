using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel;
using HIN_PE_PORTAL.ViewModels;
using HIN_PE_PORTAL.Views;
using System;

namespace HIN_PE_PORTAL;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var navigationService = new Services.NavigationService();

        navigationService.NavigateTo<ViewModels.MainViewModel>();

		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(navigationService)
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainWindowViewModel(navigationService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
