using CommunityToolkit.Mvvm.ComponentModel;

namespace csm.Client.Services;

public class NavigationService : INavigationService
{
    private readonly Func<Type, ObservableObject> _viewModelFactory;
    private ObservableObject? _currentViewModel;

    public NavigationService(Func<Type, ObservableObject> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory;
    }

    public ObservableObject? CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            if (ReferenceEquals(_currentViewModel, value))
                return;

            _currentViewModel = value;
            CurrentViewModelChanged?.Invoke();
        }
    }

    public event Action? CurrentViewModelChanged;

    public TViewModel NavigateTo<TViewModel>() where TViewModel : ObservableObject
    {
        var viewModel = (TViewModel)_viewModelFactory(typeof(TViewModel));
        CurrentViewModel = viewModel;
        return viewModel;
    }

    public void NavigateTo(ObservableObject viewModel)
    {
        CurrentViewModel = viewModel;
    }
}
