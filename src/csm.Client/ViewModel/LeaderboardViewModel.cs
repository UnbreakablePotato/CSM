using System.Collections.ObjectModel;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.DTO;
using csm.Client.Services;

namespace csm.Client.ViewModel;

public partial class LeaderboardViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly ICSMApiService _apiService;
    private readonly IDataDragonService _datadragon;

    private readonly ClientCache _cache;

    public ObservableCollection<LeaderboardRow> Players { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsEmpty => !IsLoading && !HasError && Players.Count == 0;

    public LeaderboardViewModel(INavigationService navigationService, ICSMApiService apiService, IDataDragonService datadragon, ClientCache cache)
    {
        _navigationService = navigationService;
        _apiService = apiService;
        _datadragon = datadragon;
        _cache = cache;
    }

    [RelayCommand]
    public async Task LoadLeaderboardAsync(CancellationToken cancellationToken = default)
    {
        IsLoading = true;
        ErrorMessage = null;

        var cachedLeaderboard = _cache.Get<IReadOnlyList<LeaderboardRow>>("Leaderboard");

        if (cachedLeaderboard is not null)
        {
            Players.Clear();
            foreach (var row in cachedLeaderboard)
            {
                Players.Add(row);
            }
            _ = LoadSummonerIcons(Players.ToList(), cancellationToken);
            IsLoading = false;
            return;
        }

        try
        {
            var response = await _apiService.GetLeaderboardAsync(cancellationToken);
            Players.Clear();
            if (response?.Entries is { Count: > 0 } entries)
            {
                string server = string.IsNullOrWhiteSpace(response.Server) ? "EUW" : response.Server;
                int rank = 1;
                foreach (var entry in entries.OrderByDescending(e => e.LeaguePoints))
                {
                    Players.Add(new LeaderboardRow
                    {
                        Rank = rank++,
                        Server = server,
                        GameName = entry.GameName ?? string.Empty,
                        TagLine = entry.TagLine ?? string.Empty,
                        LeaguePoints = entry.LeaguePoints,
                        Wins = entry.Wins,
                        Losses = entry.Losses,
                        ProfileIconId = entry.ProfileIconId,
                        Entry = entry
                    });
                }

                _cache.Set<IReadOnlyList<LeaderboardRow>>("Leaderboard", Players.ToList(), TimeSpan.FromMinutes(10));

                _ = LoadSummonerIcons(Players.ToList(), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Task was canceled, do not set an error message
        }
        catch (HttpRequestException httpEx)
        {
            ErrorMessage = $"Error loading leaderboard: {httpEx.Message}";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Loading leaderboard was canceled.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading leaderboard: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

    private async Task LoadSummonerIcons(IReadOnlyList<LeaderboardRow> entries, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(entries.Select(async entry =>
                entry.Icon = await _datadragon.GetProfileIcon(entry.ProfileIconId, cancellationToken)));
        }
        catch (OperationCanceledException)
        {
            // Ignore cancellation
        }
    }

    [RelayCommand]
    private void NavigateToPlayerDetails(LeaderboardRow player)
    {
        if (player == null || player.Entry == null)
            return;

        var profileViewModel = new ProfileViewModel(_navigationService, _apiService, _datadragon, player.Entry, player.Server, player.Icon);
        _navigationService.NavigateTo(profileViewModel);
        _ = profileViewModel.LoadProfileAsync();
    }

    [RelayCommand]
    public async Task LoadServerLeaderboard(string server, CancellationToken cancellationToken = default)
    {
        IsLoading = true;
        ErrorMessage = null;
        var cachedLeaderboard = _cache.Get<IReadOnlyList<LeaderboardRow>>($"Leaderboard_{server}");
        if (cachedLeaderboard is not null)
        {
            Players.Clear();
            foreach (var row in cachedLeaderboard)
            {
                Players.Add(row);
            }
            _ = LoadSummonerIcons(Players.ToList(), cancellationToken);
            IsLoading = false;
            return;
        }
        try
        {
            var response = await _apiService.GetServerSpecificLeaderboardAsync(server, cancellationToken);
            Players.Clear();
            if (response?.Entries is { Count: > 0 } entries)
            {
                int rank = 1;
                foreach (var entry in entries.OrderByDescending(e => e.LeaguePoints))
                {
                    Players.Add(new LeaderboardRow
                    {
                        Rank = rank++,
                        Server = server,
                        GameName = entry.GameName ?? string.Empty,
                        TagLine = entry.TagLine ?? string.Empty,
                        LeaguePoints = entry.LeaguePoints,
                        Wins = entry.Wins,
                        Losses = entry.Losses,
                        ProfileIconId = entry.ProfileIconId,
                        Entry = entry
                    });
                }
                _cache.Set<IReadOnlyList<LeaderboardRow>>($"Leaderboard_{server}", Players.ToList(), TimeSpan.FromMinutes(10));
                _ = LoadSummonerIcons(Players.ToList(), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Task was canceled, do not set an error message
        }
        catch (HttpRequestException httpEx)
        {
            ErrorMessage = $"Error loading leaderboard for server '{server}': {httpEx.Message}";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Loading leaderboard was canceled.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading leaderboard for server '{server}': {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

}
