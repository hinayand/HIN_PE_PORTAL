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
				OnPropertyChanged();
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
		}
		public void NavigateBack()
		{
			CurrentViewModel = NavigationStack.Pop();
			OnPropertyChanged(nameof(CanGoBack));
		}

		public void NavigateTo<T>() where T : ViewModelBase
		{
			if (_currentViewModel != null) {
				_navigationStack.Push(_currentViewModel);
			}

			CurrentViewModel = CreateViewModel<T>();
			OnPropertyChanged(nameof(CanGoBack));
		}

		private T CreateViewModel<T>() where T : ViewModelBase
		{
			return (T)Activator.CreateInstance(typeof(T), this);
		}
	}
}
