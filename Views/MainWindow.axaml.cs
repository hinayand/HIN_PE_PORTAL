using Avalonia.Controls;
using HIN_PE_PORTAL.ViewModels;
using HIN_PE_PORTAL.Services;

namespace HIN_PE_PORTAL.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var designNavigationService = () =>
        {
            var designNavigationService = new NavigationService();
            designNavigationService.NavigateTo<MainViewModel>();
            return designNavigationService;
        };


		Design.SetDataContext(
            this,
            new MainWindowViewModel(designNavigationService())
        );
	}
}
