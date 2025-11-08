using System;
using System.Linq;
using HIN_PE_PORTAL.Services;
using HIN_PE_PORTAL.ViewModels;

namespace HIN_PE_PORTAL
{
    class NavigationTest
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== NavigationService Diagnostic Test ===");
            
            try
            {
                // Test NavigationService functionality
                var navigationService = new NavigationService();
                
                Console.WriteLine($"Initial state:");
                Console.WriteLine($"  Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
                Console.WriteLine($"  CanGoBack: {navigationService.CanGoBack}");
                Console.WriteLine($"  Stack Count: {navigationService.NavigationStack.Count}");
                
                // Test navigation to About page
                Console.WriteLine($"\nNavigating to AboutHINPEViewModel...");
                navigationService.NavigateTo<AboutHINPEViewModel>();
                
                Console.WriteLine($"After navigation:");
                Console.WriteLine($"  Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
                Console.WriteLine($"  CanGoBack: {navigationService.CanGoBack}");
                Console.WriteLine($"  Stack Count: {navigationService.NavigationStack.Count}");
                Console.WriteLine($"  Stack contains: {string.Join(", ", navigationService.NavigationStack.Select(vm => vm.GetType().Name))}");
                
                // Test navigation back
                Console.WriteLine($"\nNavigating back...");
                navigationService.NavigateBack();
                
                Console.WriteLine($"After navigation back:");
                Console.WriteLine($"  Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
                Console.WriteLine($"  CanGoBack: {navigationService.CanGoBack}");
                Console.WriteLine($"  Stack Count: {navigationService.NavigationStack.Count}");
                
                // Test multiple navigations
                Console.WriteLine($"\nTesting multiple navigations...");
                navigationService.NavigateTo<AboutHINPEViewModel>();
                Console.WriteLine($"  After first About: Current={navigationService.CurrentViewModel?.GetType().Name}, Stack={navigationService.NavigationStack.Count}");
                
                navigationService.NavigateTo<MainViewModel>();
                Console.WriteLine($"  After Main: Current={navigationService.CurrentViewModel?.GetType().Name}, Stack={navigationService.NavigationStack.Count}");
                
                navigationService.NavigateBack();
                Console.WriteLine($"  After first back: Current={navigationService.CurrentViewModel?.GetType().Name}, Stack={navigationService.NavigationStack.Count}");
                
                navigationService.NavigateBack();
                Console.WriteLine($"  After second back: Current={navigationService.CurrentViewModel?.GetType().Name}, Stack={navigationService.NavigationStack.Count}");
                
                Console.WriteLine($"\n=== NavigationService Test Completed Successfully ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed with exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            
            Console.WriteLine($"\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}