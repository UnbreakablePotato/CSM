using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows.Media.Imaging;

namespace csm.Client.ViewModel;

public partial class BuildViewModel : ObservableObject
{
    private readonly INavigationService? _navigationService;
    private readonly ICSMApiService? _apiService;
    private readonly IDataDragonService? _datadragon;
    private readonly ILCUApiService? _lcuService;

    private readonly ClientCache _cache;

    [ObservableProperty]
    private bool _isLoading;

    public BuildViewModel(TierlistRow? champion = null, INavigationService? navigationService = null, ICSMApiService? apiService = null, IDataDragonService? datadragon = null, ILCUApiService? lcuService = null, ClientCache? cache = null)
    {
        _navigationService = navigationService;
        _apiService = apiService;
        _datadragon = datadragon;
        _lcuService = lcuService;
        _cache = cache ?? new ClientCache(new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions()));

        if (champion is null)
            return;

        ChampionName = champion.Name;
        ChampionIcon = champion.Icon;
        Position = champion.Position;
        Rank = champion.Rank;
        WinRate = champion.WinRate;
        PickRate = champion.PickRate;
        GamesPlayedV = champion.GamesPlayed;
    }

    [RelayCommand]
    public async Task LoadBuildAsync(CancellationToken cancellationToken = default)
    {
        IsLoading = true;

            try
        {
            Task<BitmapImage?>? championIconTask = null;
            Task<BitmapImage?>? passIconTask = null;
            Task<BitmapImage?>? qIconTask = null;
            Task<BitmapImage?>? wIconTask = null;
            Task<BitmapImage?>? eIconTask = null;
            Task<BitmapImage?>? rIconTask = null;

            if (_datadragon is not null && !string.IsNullOrWhiteSpace(ChampionName))
            {
                if (ChampionIcon is null)
                    championIconTask = _datadragon.GetChampionIconAsync(ChampionName, cancellationToken);

                passIconTask = _datadragon.GetChampionAbilityIcon(ChampionName, "P", cancellationToken);
                qIconTask = _datadragon.GetChampionAbilityIcon(ChampionName, "Q", cancellationToken);
                wIconTask = _datadragon.GetChampionAbilityIcon(ChampionName, "W", cancellationToken);
                eIconTask = _datadragon.GetChampionAbilityIcon(ChampionName, "E", cancellationToken);
                rIconTask = _datadragon.GetChampionAbilityIcon(ChampionName, "R", cancellationToken);
            }

            string cacheKey = $"Build_{ChampionName}_{Position}";
            DTO.Build? response = null;

            if (!string.IsNullOrWhiteSpace(ChampionName))
            {
                response = _cache.Get<DTO.Build>(cacheKey);

                if (response is null && _apiService is not null)
                {
                    response = await _apiService.GetBuildAsync(ChampionName, Position, cancellationToken);
                    if (response is not null)
                    {
                        _cache.Set<DTO.Build>(cacheKey, response, TimeSpan.FromMinutes(10));
                    }
                }
            }

            if (championIconTask is not null)
                ChampionIcon = await championIconTask;
            if (passIconTask is not null)
                PassIcon = await passIconTask;
            if (qIconTask is not null)
                QIcon = await qIconTask;
            if (wIconTask is not null)
                WIcon = await wIconTask;
            if (eIconTask is not null)
                EIcon = await eIconTask;
            if (rIconTask is not null)
                RIcon = await rIconTask;

            if (response is null)
                return;

            Build = response;

            ChampionId = response.ChampionId;
            Item0 = response.Item0;
            Item1 = response.Item1;
            Item2 = response.Item2;
            Item3 = response.Item3;
            Item4 = response.Item4;
            Item5 = response.Item5;
            PrimaryStyle = response.PrimaryStyle;
            Perk1 = response.Perk1;
            Perk2 = response.Perk2;
            Perk3 = response.Perk3;
            Perk4 = response.Perk4;
            SecondaryStyle = response.SecondaryStyle;
            SubPerk1 = response.SubPerk1;
            SubPerk2 = response.SubPerk2;
            Defense = response.Defense;
            Flex = response.Flex;
            Offense = response.Offense;
            Spell1 = response.Spell1;
            Spell2 = response.Spell2;
            Winrate = response.Winrate;
            Pickrate = response.Pickrate;
            GamesPlayed = response.GamesPlayed;

            if (_datadragon is not null)
            {
                var item0IconTask = _datadragon.GetItemIcon(Item0, cancellationToken);
                var item1IconTask = _datadragon.GetItemIcon(Item1, cancellationToken);
                var item2IconTask = _datadragon.GetItemIcon(Item2, cancellationToken);
                var item3IconTask = _datadragon.GetItemIcon(Item3, cancellationToken);
                var item4IconTask = _datadragon.GetItemIcon(Item4, cancellationToken);
                var item5IconTask = _datadragon.GetItemIcon(Item5, cancellationToken);

                var spell1IconTask = _datadragon.GetSummonerSpellIcon(Spell1, cancellationToken);
                var spell2IconTask = _datadragon.GetSummonerSpellIcon(Spell2, cancellationToken);

                var primaryTreeIconTask = _datadragon.GetRuneIcon(PrimaryStyle, cancellationToken);
                var keystoneIconTask = _datadragon.GetRuneIcon(Perk1, cancellationToken);
                var primaryRune1IconTask = _datadragon.GetRuneIcon(Perk2, cancellationToken);
                var primaryRune2IconTask = _datadragon.GetRuneIcon(Perk3, cancellationToken);
                var primaryRune3IconTask = _datadragon.GetRuneIcon(Perk4, cancellationToken);
                var secondaryTreeIconTask = _datadragon.GetRuneIcon(SecondaryStyle, cancellationToken);
                var secondaryRune1IconTask = _datadragon.GetRuneIcon(SubPerk1, cancellationToken);
                var secondaryRune2IconTask = _datadragon.GetRuneIcon(SubPerk2, cancellationToken);

                await Task.WhenAll(
                    item0IconTask,
                    item1IconTask,
                    item2IconTask,
                    item3IconTask,
                    item4IconTask,
                    item5IconTask,
                    spell1IconTask,
                    spell2IconTask,
                    primaryTreeIconTask,
                    keystoneIconTask,
                    primaryRune1IconTask,
                    primaryRune2IconTask,
                    primaryRune3IconTask,
                    secondaryTreeIconTask,
                    secondaryRune1IconTask,
                    secondaryRune2IconTask);

                Item0Icon = item0IconTask.Result;
                Item1Icon = item1IconTask.Result;
                Item2Icon = item2IconTask.Result;
                Item3Icon = item3IconTask.Result;
                Item4Icon = item4IconTask.Result;
                Item5Icon = item5IconTask.Result;

                Spell1Icon = spell1IconTask.Result;
                Spell2Icon = spell2IconTask.Result;

                PrimaryTreeIcon = primaryTreeIconTask.Result;
                KeystoneIcon = keystoneIconTask.Result;
                PrimaryRune1Icon = primaryRune1IconTask.Result;
                PrimaryRune2Icon = primaryRune2IconTask.Result;
                PrimaryRune3Icon = primaryRune3IconTask.Result;
                SecondaryTreeIcon = secondaryTreeIconTask.Result;
                SecondaryRune1Icon = secondaryRune1IconTask.Result;
                SecondaryRune2Icon = secondaryRune2IconTask.Result;
            }
        }
        catch (HttpRequestException)
        {
            // Handle HTTP request exceptions
        }
        catch (Exception)
        {
            // Handle other exceptions
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanImportBuild))]
    private async Task ImportBuildAsync(CancellationToken cancellationToken = default)
    {
        if (Build is not { } build || _lcuService is null)
            return;

        try
        {
            var page = await _lcuService.SetRunePage(build);
            Debug.WriteLine(page is null ? "Import: POST failed" : $"Import: page {page.Id}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Import: {ex}");
        }
    }

    private bool CanImportBuild() => Build is not null && _lcuService is not null;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ImportBuildCommand))]
    private DTO.Build? _build;

    [ObservableProperty]
    private int _championId;

    [ObservableProperty]
    private string _championName = string.Empty;

    [ObservableProperty]
    private BitmapImage? _championIcon;

    [ObservableProperty]
    private BitmapImage? _passIcon;

    [ObservableProperty]
    private BitmapImage? _qIcon;

    [ObservableProperty]
    private BitmapImage? _wIcon;

    [ObservableProperty]
    private BitmapImage? _eIcon;

    [ObservableProperty]
    private BitmapImage? _rIcon;

    [ObservableProperty]
    private BitmapImage? _primaryTreeIcon;

    [ObservableProperty]
    private BitmapImage? _keystoneIcon;

    [ObservableProperty]
    private BitmapImage? _primaryRune1Icon;

    [ObservableProperty]
    private BitmapImage? _primaryRune2Icon;

    [ObservableProperty]
    private BitmapImage? _primaryRune3Icon;

    [ObservableProperty]
    private BitmapImage? _secondaryTreeIcon;

    [ObservableProperty]
    private BitmapImage? _secondaryRune1Icon;

    [ObservableProperty]
    private BitmapImage? _secondaryRune2Icon;

    [ObservableProperty]
    private BitmapImage? _spell1Icon;

    [ObservableProperty]
    private BitmapImage? _spell2Icon;

    [ObservableProperty]
    private BitmapImage? _item0Icon;

    [ObservableProperty]
    private BitmapImage? _item1Icon;

    [ObservableProperty]
    private BitmapImage? _item2Icon;

    [ObservableProperty]
    private BitmapImage? _item3Icon;

    [ObservableProperty]
    private BitmapImage? _item4Icon;

    [ObservableProperty]
    private BitmapImage? _item5Icon;

    [ObservableProperty]
    private string _position = string.Empty;

    [ObservableProperty]
    private int _rank;

    [ObservableProperty]
    private double _winRate;

    [ObservableProperty]
    private double _pickRate;

    [ObservableProperty]
    private int _gamesPlayed;

    [ObservableProperty]
    private int _item0;

    [ObservableProperty]
    private int _item1;

    [ObservableProperty]
    private int _item2;

    [ObservableProperty]
    private int _item3;

    [ObservableProperty]
    private int _item4;

    [ObservableProperty]
    private int _item5;

    [ObservableProperty]
    private int _primaryStyle;

    [ObservableProperty]
    private int _perk1;

    [ObservableProperty]
    private int _perk2;

    [ObservableProperty]
    private int _perk3;

    [ObservableProperty]
    private int _perk4;

    [ObservableProperty]
    private int _secondaryStyle;

    [ObservableProperty]
    private int _subPerk1;

    [ObservableProperty]
    private int _subPerk2;

    [ObservableProperty]
    private int _defense;

    [ObservableProperty]
    private int _flex;

    [ObservableProperty]
    private int _offense;

    [ObservableProperty]
    private int _spell1;

    [ObservableProperty]
    private int _spell2;

    [ObservableProperty]
    private double _Winrate;

    [ObservableProperty]
    private double _Pickrate;

    [ObservableProperty]
    private int _GamesPlayedV;

    [ObservableProperty]
    private List<Matchup>? _matchups;
}
