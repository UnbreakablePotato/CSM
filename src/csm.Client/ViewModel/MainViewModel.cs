using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.Services;

namespace csm.Client.ViewModel;

public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private CancellationTokenSource? _navigationCts;

    public IReadOnlyList<string> Regions { get; } = ["EUW", "EUNE", "NA", "KR"];

    [ObservableProperty]
    private string _selectedRegion = "EUW";

    [ObservableProperty]
    private string _gameName = string.Empty;

    [ObservableProperty]
    private string _tag = string.Empty;

    public ObservableObject? CurrentViewModel => _navigationService.CurrentViewModel;

    public bool IsSearchVisible => CurrentViewModel is LeaderboardViewModel or TierlistViewModel or ProfileViewModel or BuildViewModel;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
    }

    private void OnCurrentViewModelChanged()
    {
        OnPropertyChanged(nameof(CurrentViewModel));
        OnPropertyChanged(nameof(IsSearchVisible));
    }

    private void CancelPendingNavigationLoad()
    {
        var previous = _navigationCts;
        _navigationCts = null;
        if (previous is not null)
        {
            previous.Cancel();
            previous.Dispose();
        }
    }

    [RelayCommand]
    private void NavigateHome()
    {
        CancelPendingNavigationLoad();
        _navigationService.NavigateTo<HomeViewModel>();
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task NavigateTierlistsAsync()
    {
        CancelPendingNavigationLoad();
        var cts = new CancellationTokenSource();
        _navigationCts = cts;

        var tierlistViewModel = _navigationService.NavigateTo<TierlistViewModel>();
        try
        {
            await tierlistViewModel.LoadTierlistAsync(cts.Token);
        }
        finally
        {
            if (ReferenceEquals(_navigationCts, cts))
            {
                _navigationCts = null;
                cts.Dispose();
            }
        }
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task NavigateLeaderboard()
    {
        CancelPendingNavigationLoad();

        var cts = new CancellationTokenSource();
        _navigationCts = cts;

        var leaderboardViewModel = _navigationService.NavigateTo<LeaderboardViewModel>();
        try
        {
            await leaderboardViewModel.LoadLeaderboardAsync(cts.Token);
        }
        finally
        {
            if (ReferenceEquals(_navigationCts, cts))
            {
                _navigationCts = null;
                cts.Dispose();
            }
        }
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task SearchAsync()
    {
        string gameName = GameName.Trim();
        string tag = Tag.Trim().TrimStart('#').Trim();
        if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tag))
            return;

        CancelPendingNavigationLoad();
        var cts = new CancellationTokenSource();
        _navigationCts = cts;

        var profile = _navigationService.NavigateTo<ProfileViewModel>();
        profile.Region = SelectedRegion;
        profile.GameName = gameName;
        profile.Tag = tag;

        try
        {
            await profile.LoadProfileAsync(cts.Token);
        }
        finally
        {
            if (ReferenceEquals(_navigationCts, cts))
            {
                _navigationCts = null;
                cts.Dispose();
            }
        }
    }
}
