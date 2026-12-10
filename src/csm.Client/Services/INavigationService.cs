using CommunityToolkit.Mvvm.ComponentModel;

namespace csm.Client.Services;

public interface INavigationService
{
    ObservableObject? CurrentViewModel { get; }
    event Action? CurrentViewModelChanged;
    TViewModel NavigateTo<TViewModel>() where TViewModel : ObservableObject;
    void NavigateTo(ObservableObject viewModel);
}
