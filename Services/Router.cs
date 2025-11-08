using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HIN_PE_PORTAL.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace HIN_PE_PORTAL.Services
{
    public interface INavigationService
    {
        ViewModelBase CurrentViewModel { get; set; }
        Stack<ViewModelBase> NavigationStack { get; }
        void NavigateTo<T>() where T : ViewModelBase;
        void NavigateBack();
        bool CanGoBack { get; }
    }

    public partial class NavigationService : ObservableObject, INavigationService
    {
        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set {
                SetProperty(ref _currentViewModel, value);
                Debug.WriteLine($"NavigationService: CurrentViewModel changed to {value?.GetType().Name}");
            }
        }

        public readonly Stack<ViewModelBase> _navigationStack = new();
        public Stack<ViewModelBase> NavigationStack
        {
            get => _navigationStack;
        }

        public bool CanGoBack => _navigationStack.Count > 0;

        public NavigationService()
        {
            _currentViewModel = new MainViewModel(this);
            Debug.WriteLine($"NavigationService: Initialized with MainViewModel");
        }
        
        public void NavigateBack()
        {
            if (!CanGoBack)
            {
                Debug.WriteLine("NavigationService: Cannot go back - navigation stack is empty");
                return;
            }
            
            var previousViewModel = NavigationStack.Pop();
            CurrentViewModel = previousViewModel;
            OnPropertyChanged(nameof(CanGoBack));
            Debug.WriteLine($"NavigationService: Navigated back to {previousViewModel.GetType().Name}");
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            Debug.WriteLine($"NavigationService: NavigateTo<{typeof(T).Name}> called");
            
            if (_currentViewModel != null) {
                _navigationStack.Push(_currentViewModel);
                Debug.WriteLine($"NavigationService: Pushed {_currentViewModel.GetType().Name} to navigation stack");
            }

            try
            {
                var newViewModel = CreateViewModel<T>();
                CurrentViewModel = newViewModel;
                OnPropertyChanged(nameof(CanGoBack));
                Debug.WriteLine($"NavigationService: Successfully navigated to {typeof(T).Name}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"NavigationService: Failed to create {typeof(T).Name}: {ex.Message}");
                throw;
            }
        }

        private T CreateViewModel<T>() where T : ViewModelBase
        {
            try
            {
                var instance = Activator.CreateInstance(typeof(T), this);
                return instance != null ? (T)instance : throw new InvalidOperationException($"Failed to create instance of {typeof(T).Name}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"NavigationService: CreateViewModel<{typeof(T).Name}> failed: {ex.Message}");
                throw new InvalidOperationException($"Failed to create {typeof(T).Name}. Ensure it has a constructor that accepts NavigationService.", ex);
            }
        }
    }
}
