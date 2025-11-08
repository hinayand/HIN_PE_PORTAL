using System;
using System.Linq;
using HIN_PE_PORTAL.Services;
using HIN_PE_PORTAL.ViewModels;

namespace HIN_PE_PORTAL.Tests
{
    public class NavigationServiceTests
    {
        public static void TestNavigation()
        {
            Console.WriteLine("=== NavigationService Tests ===");
            
            // Test 1: Initial state
            var navigationService = new NavigationService();
            Console.WriteLine($"Test 1 - Initial ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
            Console.WriteLine($"Test 1 - CanGoBack: {navigationService.CanGoBack}");
            Console.WriteLine($"Test 1 - Stack Count: {navigationService.NavigationStack.Count}");
            
            // Test 2: Navigate to About
            Console.WriteLine("\nTest 2 - Navigating to AboutHINPEViewModel...");
            navigationService.NavigateTo<AboutHINPEViewModel>();
            Console.WriteLine($"Test 2 - Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
            Console.WriteLine($"Test 2 - CanGoBack: {navigationService.CanGoBack}");
            Console.WriteLine($"Test 2 - Stack Count: {navigationService.NavigationStack.Count}");
            Console.WriteLine($"Test 2 - Stack contains: {string.Join(", ", navigationService.NavigationStack.Select(vm => vm.GetType().Name))}");
            
            // Test 3: Navigate back
            Console.WriteLine("\nTest 3 - Navigating back...");
            navigationService.NavigateBack();
            Console.WriteLine($"Test 3 - Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
            Console.WriteLine($"Test 3 - CanGoBack: {navigationService.CanGoBack}");
            Console.WriteLine($"Test 3 - Stack Count: {navigationService.NavigationStack.Count}");
            
            // Test 4: Try to navigate back when stack is empty
            Console.WriteLine("\nTest 4 - Trying to navigate back with empty stack...");
            navigationService.NavigateBack();
            Console.WriteLine($"Test 4 - Current ViewModel: {navigationService.CurrentViewModel?.GetType().Name}");
            Console.WriteLine($"Test 4 - CanGoBack: {navigationService.CanGoBack}");
            
            Console.WriteLine("\n=== All Tests Completed ===");
        }
    }
}