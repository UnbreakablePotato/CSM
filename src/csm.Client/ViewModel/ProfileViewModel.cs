using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.Services;

namespace csm.Client.ViewModel;

public partial class ProfileViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly ICSMApiService _apiService;
    private readonly IDataDragonService _datadragon;
    private CancellationTokenSource? _loadCts;

    public ObservableCollection<MostPlayed> MostPlayedChampions { get; } = [];

    public ObservableCollection<MatchHistoryRow> PreviousMatches { get; } = [];

    public ProfileViewModel(
        INavigationService navigationService,
        ICSMApiService apiService,
        IDataDragonService datadragon,
        DTO.Entry? player = null,
        string? server = null,
        BitmapImage? initialProfileIcon = null)
    {
        _navigationService = navigationService;
        _apiService = apiService;
        _datadragon = datadragon;

        if (player is null)
            return;

        Region = string.IsNullOrWhiteSpace(server) ? "EUW" : server;
        GameName = player.GameName ?? string.Empty;
        Tag = player.TagLine ?? string.Empty;
        LeaguePoints = player.LeaguePoints;
        Wins = player.Wins;
        Losses = player.Losses;
        Winrate = TotalGames > 0 ? Math.Round((double)Wins / TotalGames * 100.0, 1) : 0;
        ProfileIconId = player.ProfileIconId;
        ProfileIcon = initialProfileIcon;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ServerDisplay))]
    private string _region = "EUW";

    [ObservableProperty]
    private string _gameName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TagDisplay))]
    private string _tag = string.Empty;

    [ObservableProperty]
    private int _profileIconId;

    [ObservableProperty]
    private int _summonerLevel;

    [ObservableProperty]
    private BitmapImage? _profileIcon;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RankDisplay))]
    [NotifyPropertyChangedFor(nameof(HasRankedStats))]
    private string _tier = "UNRANKED";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RankDisplay))]
    private string _rank = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LpDisplay))]
    private int _leaguePoints;

    [ObservableProperty]
    private BitmapImage? _rankIcon;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalGames))]
    [NotifyPropertyChangedFor(nameof(HasGames))]
    [NotifyPropertyChangedFor(nameof(WinLossDisplay))]
    [NotifyPropertyChangedFor(nameof(WinsDisplay))]
    private int _wins;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalGames))]
    [NotifyPropertyChangedFor(nameof(HasGames))]
    [NotifyPropertyChangedFor(nameof(WinLossDisplay))]
    [NotifyPropertyChangedFor(nameof(LossesDisplay))]
    private int _losses;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WinrateDisplay))]
    [NotifyPropertyChangedFor(nameof(IsPositiveWinrate))]
    private double _winrate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KdaDisplay))]
    private double _kda;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(ShowNotFound))]
    [NotifyPropertyChangedFor(nameof(ShowContent))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(ShowNotFound))]
    [NotifyPropertyChangedFor(nameof(ShowContent))]
    private string? _errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowNotFound))]
    [NotifyPropertyChangedFor(nameof(ShowContent))]
    private bool _isNotFound;

    [ObservableProperty]
    private string _notFoundMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowContent))]
    private bool _hasLoadedProfile;

    public bool HasError => !IsLoading && !string.IsNullOrEmpty(ErrorMessage);

    public bool ShowNotFound => !IsLoading && !HasError && IsNotFound;

    public bool ShowContent => !IsLoading && !HasError && !IsNotFound && HasLoadedProfile;

    public bool HasMostPlayed => MostPlayedChampions.Count > 0;

    public bool IsMostPlayedEmpty => MostPlayedChampions.Count == 0;

    public bool HasPreviousMatches => PreviousMatches.Count > 0;

    public bool IsPreviousMatchesEmpty => PreviousMatches.Count == 0;

    public bool HasRankedStats => !string.IsNullOrWhiteSpace(Tier) && !string.Equals(Tier, "UNRANKED", StringComparison.OrdinalIgnoreCase);

    public int TotalGames => Wins + Losses;

    public bool HasGames => TotalGames > 0;

    public bool IsPositiveWinrate => Winrate >= 50.0;

    public string ServerDisplay => FormatServerDisplay(Region);

    public string TagDisplay => string.IsNullOrWhiteSpace(Tag) ? string.Empty : $"#{Tag}";

    public string RankDisplay => FormatRankDisplay(Tier, Rank);

    public string LpDisplay => $"{LeaguePoints:N0} LP";

    public string WinLossDisplay => $"{Wins}W {Losses}L";

    public string WinsDisplay => $"{Wins}W";

    public string LossesDisplay => $"{Losses}L";

    public string WinrateDisplay => $"{Winrate:F1}%";

    public string KdaDisplay => $"{Kda:F2} : 1";

    [RelayCommand]
    public async Task LoadProfileAsync(CancellationToken cancellationToken = default)
    {
        var previousCts = _loadCts;
        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loadCts = linkedCts;
        if (previousCts is not null)
        {
            previousCts.Cancel();
            previousCts.Dispose();
        }

        string region = string.IsNullOrWhiteSpace(Region) ? "EUW" : Region.Trim();
        string gameName = GameName.Trim();
        string tag = Tag.Trim().TrimStart('#').Trim();

        Region = region;
        GameName = gameName;
        Tag = tag;

        if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tag))
        {
            ClearProfileCollections();
            HasLoadedProfile = false;
            ErrorMessage = null;
            IsNotFound = true;
            NotFoundMessage = "Enter both a game name and tag to look up a summoner profile.";
            IsLoading = false;
            return;
        }

        IsLoading = true;
        ErrorMessage = null;
        IsNotFound = false;
        NotFoundMessage = string.Empty;

        try
        {
            var ct = linkedCts.Token;
            var response = await _apiService.GetSummonerProfileAsync(region, gameName, tag, ct);

            if (ct.IsCancellationRequested)
                return;

            if (response is null)
            {
                ClearProfileCollections();
                HasLoadedProfile = false;
                IsNotFound = true;
                NotFoundMessage = $"Summoner '{gameName}#{tag}' on {FormatServerDisplay(region)} was not found.";
                return;
            }

            Region = string.IsNullOrWhiteSpace(response.Server) ? region : response.Server;
            GameName = response.GameName;
            Tag = response.TagLine;
            ProfileIconId = response.ProfileIcon;
            SummonerLevel = response.SummonerLevel;
            Tier = string.IsNullOrWhiteSpace(response.Tier) ? "UNRANKED" : response.Tier;
            Rank = response.Rank ?? string.Empty;
            LeaguePoints = response.LeaguePoints;
            Wins = response.Wins;
            Losses = response.Losses;
            Winrate = response.Winrate;
            Kda = response.Kda;

            MostPlayedChampions.Clear();
            if (response.MostPlayedChampions is { Count: > 0 } mostPlayed)
            {
                foreach (var champ in mostPlayed)
                {
                    MostPlayedChampions.Add(new MostPlayed
                    {
                        ChampionId = champ.ChampionId,
                        ChampionName = champ.ChampionName,
                        GamesPlayed = champ.GamesPlayed,
                        Wins = champ.Wins,
                        Losses = champ.Losses,
                        Winrate = champ.Winrate,
                        Kda = champ.Kda
                    });
                }
            }

            PreviousMatches.Clear();
            if (response.PreviousMatches is { Count: > 0 } matches)
            {
                foreach (var match in matches)
                {
                    int[] normalizedItems = new int[7];
                    if (match.Items is not null)
                    {
                        Array.Copy(match.Items, normalizedItems, Math.Min(match.Items.Length, 7));
                    }

                    PreviousMatches.Add(new MatchHistoryRow
                    {
                        MatchId = match.MatchId,
                        ChampionId = match.ChampionId,
                        ChampionName = match.ChampionName,
                        Position = match.Position,
                        Kills = match.Kills,
                        Deaths = match.Deaths,
                        Assists = match.Assists,
                        Kda = match.Kda,
                        Win = match.Win,
                        Cs = match.Cs,
                        SummonerSpell1Id = match.SummonerSpell1Id,
                        SummonerSpell2Id = match.SummonerSpell2Id,
                        Items = normalizedItems
                    });
                }
            }

            NotifyCollectionStateChanged();
            HasLoadedProfile = true;

            var mostPlayedSnapshot = MostPlayedChampions.ToList();
            var matchesSnapshot = PreviousMatches.ToList();
            _ = LoadIconsAsync(ProfileIconId, Tier, mostPlayedSnapshot, matchesSnapshot, ct);
        }
        catch (OperationCanceledException) when (linkedCts.IsCancellationRequested)
        {
            // Superseded by another search or navigation; do not display an error.
        }
        catch (TaskCanceledException)
        {
            HasLoadedProfile = false;
            ErrorMessage = "Request timed out while contacting the CSM server.";
        }
        catch (HttpRequestException ex)
        {
            HasLoadedProfile = false;
            ErrorMessage = $"Unable to reach the CSM server ({ex.Message}).";
        }
        catch (Exception ex)
        {
            HasLoadedProfile = false;
            ErrorMessage = $"Failed to load summoner profile: {ex.Message}";
        }
        finally
        {
            if (ReferenceEquals(_loadCts, linkedCts))
            {
                IsLoading = false;
            }
        }
    }

    private async Task LoadIconsAsync(
        int profileIconId,
        string tier,
        IReadOnlyList<MostPlayed> mostPlayed,
        IReadOnlyList<MatchHistoryRow> matches,
        CancellationToken cancellationToken)
    {
        try
        {
            var tasks = new List<Task>
            {
                LoadProfileIconAsync(profileIconId, cancellationToken),
                LoadRankIconAsync(tier, cancellationToken)
            };

            foreach (var champ in mostPlayed)
            {
                tasks.Add(LoadMostPlayedIconAsync(champ, cancellationToken));
            }

            foreach (var match in matches)
            {
                tasks.Add(LoadMatchIconsAsync(match, cancellationToken));
            }

            await Task.WhenAll(tasks);
        }
        catch (OperationCanceledException)
        {
            // Ignore cancellation when navigating away or reloading.
        }
    }

    private async Task LoadProfileIconAsync(int profileIconId, CancellationToken cancellationToken)
    {
        var icon = await _datadragon.GetProfileIcon(profileIconId, cancellationToken);
        if (!cancellationToken.IsCancellationRequested && icon is not null)
            ProfileIcon = icon;
    }

    private async Task LoadRankIconAsync(string tier, CancellationToken cancellationToken)
    {
        var icon = await _datadragon.GetRankIconAsync(tier, cancellationToken);
        if (!cancellationToken.IsCancellationRequested)
            RankIcon = icon;
    }

    private async Task LoadMostPlayedIconAsync(MostPlayed champ, CancellationToken cancellationToken)
    {
        var icon = await _datadragon.GetChampionIconAsync(champ.ChampionName, cancellationToken);
        if (!cancellationToken.IsCancellationRequested)
            champ.Icon = icon;
    }

    private async Task LoadMatchIconsAsync(MatchHistoryRow match, CancellationToken cancellationToken)
    {
        var champTask = _datadragon.GetChampionIconAsync(match.ChampionName, cancellationToken);
        var spell1Task = match.SummonerSpell1Id > 0
            ? _datadragon.GetSummonerSpellIcon(match.SummonerSpell1Id, cancellationToken)
            : Task.FromResult<BitmapImage?>(null);
        var spell2Task = match.SummonerSpell2Id > 0
            ? _datadragon.GetSummonerSpellIcon(match.SummonerSpell2Id, cancellationToken)
            : Task.FromResult<BitmapImage?>(null);

        var itemTasks = new Task<BitmapImage?>[7];
        for (int i = 0; i < 7; i++)
        {
            int itemId = match.Items[i];
            itemTasks[i] = itemId > 0
                ? _datadragon.GetItemIcon(itemId, cancellationToken)
                : Task.FromResult<BitmapImage?>(null);
        }

        await Task.WhenAll(
            champTask,
            spell1Task,
            spell2Task,
            itemTasks[0],
            itemTasks[1],
            itemTasks[2],
            itemTasks[3],
            itemTasks[4],
            itemTasks[5],
            itemTasks[6]);

        if (cancellationToken.IsCancellationRequested)
            return;

        match.ChampionIcon = champTask.Result;
        match.Spell1Icon = spell1Task.Result;
        match.Spell2Icon = spell2Task.Result;
        match.Item0Icon = itemTasks[0].Result;
        match.Item1Icon = itemTasks[1].Result;
        match.Item2Icon = itemTasks[2].Result;
        match.Item3Icon = itemTasks[3].Result;
        match.Item4Icon = itemTasks[4].Result;
        match.Item5Icon = itemTasks[5].Result;
        match.TrinketIcon = itemTasks[6].Result;
    }

    private void ClearProfileCollections()
    {
        MostPlayedChampions.Clear();
        PreviousMatches.Clear();
        NotifyCollectionStateChanged();
    }

    private void NotifyCollectionStateChanged()
    {
        OnPropertyChanged(nameof(HasMostPlayed));
        OnPropertyChanged(nameof(IsMostPlayedEmpty));
        OnPropertyChanged(nameof(HasPreviousMatches));
        OnPropertyChanged(nameof(IsPreviousMatchesEmpty));
    }

    private static string FormatServerDisplay(string? server)
    {
        if (string.IsNullOrWhiteSpace(server))
            return "EUW";

        return server.Trim().ToUpperInvariant() switch
        {
            "EUW1" or "EUW" => "EUW",
            "EUN1" or "EUNE" => "EUNE",
            "NA1" or "NA" => "NA",
            "KR" => "KR",
            string other => other
        };
    }

    private static string FormatRankDisplay(string? tier, string? rank)
    {
        if (string.IsNullOrWhiteSpace(tier) || string.Equals(tier, "UNRANKED", StringComparison.OrdinalIgnoreCase))
            return "Unranked";

        string upperTier = tier.Trim().ToUpperInvariant();
        string formattedTier = upperTier switch
        {
            "CHALLENGER" => "Challenger",
            "GRANDMASTER" => "Grandmaster",
            "MASTER" => "Master",
            "DIAMOND" => "Diamond",
            "EMERALD" => "Emerald",
            "PLATINUM" => "Platinum",
            "GOLD" => "Gold",
            "SILVER" => "Silver",
            "BRONZE" => "Bronze",
            "IRON" => "Iron",
            _ => char.ToUpperInvariant(upperTier[0]) + upperTier[1..].ToLowerInvariant()
        };

        if (upperTier is "CHALLENGER" or "GRANDMASTER" or "MASTER")
            return formattedTier;

        return string.IsNullOrWhiteSpace(rank)
            ? formattedTier
            : $"{formattedTier} {rank.Trim().ToUpperInvariant()}";
    }
}
