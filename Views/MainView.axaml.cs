using Avalonia.Controls;
using HIN_PE_PORTAL.Services;
using HIN_PE_PORTAL.ViewModels;

namespace HIN_PE_PORTAL.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
		var designNavigationService = () =>
		{
			var designNavigationService = new NavigationService();
			designNavigationService.NavigateTo<MainViewModel>();
			return designNavigationService;
		};
		this.DataContext = new MainViewModel(designNavigationService());
	}
}
