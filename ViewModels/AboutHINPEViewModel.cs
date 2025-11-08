using CommunityToolkit.Mvvm.Input;
using HIN_PE_PORTAL.Services;

namespace HIN_PE_PORTAL.ViewModels
{
    public partial class AboutHINPEViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        public AboutHINPEViewModel(NavigationService navigationService) {
            _navigationService = navigationService;
        }

        [RelayCommand]
        public void GoBack()
        {
            _navigationService.NavigateBack();
        }
    }
}
