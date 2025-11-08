using CommunityToolkit.Mvvm;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HIN_PE_PORTAL.Services;
using System.ComponentModel;
using System.Diagnostics;

namespace HIN_PE_PORTAL.ViewModels
{

	public partial class MainViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		public MainViewModel(NavigationService navigationService) {
			_navigationService = navigationService;
		}

		[RelayCommand]
		public void GoToAboutView()
		{
			_navigationService.NavigateTo<AboutHINPEViewModel>();
		}
	}
}
