using System.Collections.ObjectModel;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.Services;

namespace csm.Client.ViewModel;

public partial class TierlistViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly ICSMApiService _apiService;
    private readonly IDataDragonService _datadragon;
    private readonly ILCUApiService _lcuService;

    private readonly ClientCache _cache;
    public ObservableCollection<TierlistRow> Champions { get; } = [];

    public IReadOnlyList<string> Positions { get; } = ["ALL", "TOP", "JUNGLE", "MIDDLE", "BOTTOM", "UTILITY"];

    [ObservableProperty]
    private string _selectedPosition = "ALL";

    private CancellationTokenSource? _selectedPositionCts;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    private string? _errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsEmpty => !IsLoading && !HasError && Champions.Count == 0;

    public TierlistViewModel(INavigationService navigationService, ICSMApiService apiService, IDataDragonService datadragon, ILCUApiService lcuService, ClientCache cache)
    {
        _navigationService = navigationService;
        _apiService = apiService;
        _datadragon = datadragon;
        _lcuService = lcuService;
        _cache = cache;
    }

    partial void OnSelectedPositionChanged(string value)
    {
        _ = LoadSelectedPositionAsync(value);
    }

    private void CancelPendingPositionLoad()
    {
        var previous = _selectedPositionCts;
        _selectedPositionCts     = null;
        if (previous is not null)
        {
            previous.Cancel();
            previous.Dispose();
        }
    }

    private async Task LoadSelectedPositionAsync(string server)
    {
        CancelPendingPositionLoad();
        var cts = new CancellationTokenSource();
        _selectedPositionCts = cts;
        try
        {
            await LoadTierlistAsync(cts.Token);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // Navigation cancelled the request; do not display an error.
        }
    }

    [RelayCommand]
    public async Task LoadTierlistAsync(CancellationToken cancellationToken = default)
    {
        //CancelPendingPositionLoad();
       await LoadSpecificTierList(SelectedPosition, cancellationToken);
    }

    private async Task LoadAll(CancellationToken cancellationToken)
    {
        IsLoading = true;
        ErrorMessage = null;

        var cachedTierlist = _cache.Get<IReadOnlyList<TierlistRow>>("Tierlist");

        if (cachedTierlist is not null)
        {
            Champions.Clear();
            foreach (var row in cachedTierlist)
            {
                Champions.Add(row);
            }
            _ = LoadIconsAsync(Champions.ToList(), cancellationToken);
            IsLoading = false;
            return;
        }


        try
        {
            var response = await _apiService.GetTierlistAsync(cancellationToken);

            Champions.Clear();
            if (response?.TierlistCollection is { Count: > 0 } rows)
            {
                foreach (var row in rows.OrderBy(r => r.Rank))
                {
                    Champions.Add(new TierlistRow
                    {
                        Rank = row.Rank,
                        Name = row.ChampionName,
                        Position = row.Position,
                        WinRate = row.Winrate / 100.0,
                        PickRate = row.Pickrate / 100.0,
                        GamesPlayed = (int)Math.Round(row.TotalGames)
                    });
                }

                _cache.Set<IReadOnlyList<TierlistRow>>("Tierlist", Champions.ToList(), TimeSpan.FromMinutes(10));

                _ = LoadIconsAsync(Champions.ToList(), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Navigation cancelled the request; do not display an error.
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Request timed out while contacting the CSM server.";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"Unable to reach the CSM server ({ex.Message}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load tier list: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(IsEmpty));
        }
    }

    private async Task LoadIconsAsync(IReadOnlyList<TierlistRow> rows, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(rows.Select(async row =>
                row.Icon = await _datadragon.GetChampionIconAsync(row.Name, cancellationToken)));
        }
        catch (OperationCanceledException)
        {
        }
    }

    [RelayCommand]
    private void OpenBuild(TierlistRow? champion)
    {
        var buildViewModel = new BuildViewModel(champion, _navigationService, _apiService, _datadragon, _lcuService, _cache);
        _navigationService.NavigateTo(buildViewModel);
        _ = buildViewModel.LoadBuildAsync();
    }

    [RelayCommand]

    public async Task LoadSpecificTierList(string position, CancellationToken cancellationToken = default)
    {
        IsLoading = true;
        ErrorMessage = null;

        if (position == "ALL")
        {
            await LoadAll(cancellationToken);
            return;
        }

        var cachedTierlist = _cache.Get<IReadOnlyList<TierlistRow>>($"Tierlist_{position}");

        if (cachedTierlist is not null)
        {
            Champions.Clear();
            foreach (var row in cachedTierlist)
            {
                Champions.Add(row);
            }
            _ = LoadIconsAsync(Champions.ToList(), cancellationToken);
            IsLoading = false;
            return;
        }

        try
        {
            var response = await _apiService.GetSpecificTierlistAsync(position, cancellationToken);
            Champions.Clear();
            if (response?.TierlistCollection is { Count: > 0 } rows)
            {
                foreach (var row in rows.OrderBy(r => r.Rank))
                {
                    Champions.Add(new TierlistRow
                    {
                        Rank = row.Rank,
                        Name = row.ChampionName,
                        Position = row.Position,
                        WinRate = row.Winrate / 100.0,
                        PickRate = row.Pickrate / 100.0,
                        GamesPlayed = (int)Math.Round(row.TotalGames)
                    });
                }
                _cache.Set<IReadOnlyList<TierlistRow>>($"Tierlist_{position}", Champions.ToList(), TimeSpan.FromMinutes(10));
                _ = LoadIconsAsync(Champions.ToList(), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Navigation cancelled the request; do not display an error.
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Request timed out while contacting the CSM server.";
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"Unable to reach the CSM server ({ex.Message}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load tier list: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(IsEmpty));
        }
    }
}
