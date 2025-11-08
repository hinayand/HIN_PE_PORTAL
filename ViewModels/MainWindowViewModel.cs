using HIN_PE_PORTAL.Services;

using CommunityToolkit.Mvvm.ComponentModel;
using HIN_PE_PORTAL.Views;

namespace HIN_PE_PORTAL.ViewModels
{
	public partial class MainWindowViewModel : ObservableObject
	{
		public readonly INavigationService _navigationService;
		public ViewModelBase CurrentViewModel => _navigationService.CurrentViewModel;
		public bool CanGoBack => _navigationService.CanGoBack;
		public MainWindowViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;
		}

		// For only Designer use Construction function
		//public MainWindowViewModel()
		//{
		//	_navigationService = new NavigationService();
		//	_navigationService.NavigateTo<MainViewModel>();
		//}
	}
}
