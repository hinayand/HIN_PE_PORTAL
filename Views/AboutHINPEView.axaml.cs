using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HIN_PE_PORTAL.Services;
using HIN_PE_PORTAL.ViewModels;

namespace HIN_PE_PORTAL.Views
{

    public partial class AboutHINPEView : UserControl
    {
        public AboutHINPEView()
        {
            InitializeComponent();
			var designNavigationService = () =>
			{
				var designNavigationService = new NavigationService();
				designNavigationService.NavigateTo<AboutHINPEViewModel>();
				return designNavigationService;
			};
			Design.SetDataContext(this, new AboutHINPEViewModel(designNavigationService()));
		}
    }
}