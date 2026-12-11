using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Media.Imaging;

namespace csm.Client.Services;

public class DataDragonService : IDataDragonService, IDisposable
{
    private const string DataDragonVersion = "16.23.1";
    private const string CdnBaseUrl = "https://ddragon.leagueoflegends.com/cdn/";

    private readonly HttpClient _httpClient;
    private readonly ConcurrentDictionary<string, Task<BitmapImage?>> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, Task<Dictionary<string, string>?>> _abilityPathCache = new(StringComparer.OrdinalIgnoreCase);

    private readonly object _summonerSpellLock = new();
    private Task<Dictionary<int, string>?>? _summonerSpellMapTask;

    private readonly object _runeIconLock = new();
    private Task<Dictionary<int, string>?>? _runeIconMapTask;

    private readonly object _rankIconLock = new();
    private Task<Dictionary<string, string>>? _rankIconMapTask;

    private static readonly Dictionary<string, string> FallbackRankIconPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        ["IRON"] = "img/ranked/Ranked_Iron.png",
        ["BRONZE"] = "img/ranked/Ranked_Bronze.png",
        ["SILVER"] = "img/ranked/Ranked_Silver.png",
        ["GOLD"] = "img/ranked/Ranked_Gold.png",
        ["PLATINUM"] = "img/ranked/Ranked_Platinum.png",
        ["EMERALD"] = "img/ranked/Ranked_Emerald.png",
        ["DIAMOND"] = "img/ranked/Ranked_Diamond.png",
        ["MASTER"] = "img/ranked/Ranked_Master.png",
        ["GRANDMASTER"] = "img/ranked/Ranked_GrandMaster.png",
        ["CHALLENGER"] = "img/ranked/Ranked_Challenger.png",
        ["PROVISIONAL"] = "img/ranked/Ranked_Provisional.png"
    };

    public DataDragonService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(CdnBaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public Task<BitmapImage?> GetChampionIconAsync(string championName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(championName))
            return Task.FromResult<BitmapImage?>(null);

        string normalizedName = string.Equals(championName, "FiddleSticks", StringComparison.Ordinal)
            ? "Fiddlesticks"
            : championName;

        string cacheKey = $"champion:{normalizedName}";
        string url = $"{DataDragonVersion}/img/champion/{Uri.EscapeDataString(normalizedName)}.png";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return task.WaitAsync(cancellationToken);
    }

    public async Task<BitmapImage?> GetChampionAbilityIcon(string championName, string ability, CancellationToken cancellation = default)
    {
        if (string.IsNullOrWhiteSpace(championName) || string.IsNullOrWhiteSpace(ability))
            return null;

        string normalizedAbility = ability.Trim().ToUpperInvariant();
        if (normalizedAbility == "PASSIVE")
            normalizedAbility = "P";

        if (normalizedAbility != "P" && normalizedAbility != "Q" && normalizedAbility != "W" && normalizedAbility != "E" && normalizedAbility != "R")
            return null;

        var abilityPaths = await _abilityPathCache
            .GetOrAdd(championName, DownloadAbilityPathsAsync)
            .WaitAsync(cancellation);

        if (abilityPaths is null || !abilityPaths.TryGetValue(normalizedAbility, out string? imageRelativePath))
            return null;

        string cacheKey = $"ability:{championName}:{normalizedAbility}";
        string url = $"{DataDragonVersion}/{imageRelativePath}";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return await task.WaitAsync(cancellation);
    }

    public Task<BitmapImage?> GetProfileIcon(int profileIconId, CancellationToken cancellation = default)
    {
        if (profileIconId < 0)
            return Task.FromResult<BitmapImage?>(null);

        string cacheKey = $"profile:{profileIconId}";
        string url = $"{DataDragonVersion}/img/profileicon/{profileIconId}.png";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return task.WaitAsync(cancellation);
    }

    public async Task<BitmapImage?> GetRankIconAsync(string tier, CancellationToken cancellationToken = default)
    {
        string normalizedTier = string.IsNullOrWhiteSpace(tier)
            ? "PROVISIONAL"
            : tier.Trim().ToUpperInvariant();

        if (normalizedTier == "UNRANKED")
            normalizedTier = "PROVISIONAL";

        Task<Dictionary<string, string>> mapTask;
        lock (_rankIconLock)
        {
            _rankIconMapTask ??= DownloadRankIconMapAsync();
            mapTask = _rankIconMapTask;
        }

        var rankMap = await mapTask.WaitAsync(cancellationToken);
        if (!rankMap.TryGetValue(normalizedTier, out string? rankIconPath) &&
            !rankMap.TryGetValue("PROVISIONAL", out rankIconPath))
        {
            return null;
        }

        string cacheKey = $"rank:{normalizedTier}";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, rankIconPath));
        return await task.WaitAsync(cancellationToken);
    }

    public Task<BitmapImage?> GetItemIcon(int itemId, CancellationToken cancellation = default)
    {
        if (itemId <= 0)
            return Task.FromResult<BitmapImage?>(null);

        string cacheKey = $"item:{itemId}";
        string url = $"{DataDragonVersion}/img/item/{itemId}.png";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return task.WaitAsync(cancellation);
    }

    public async Task<BitmapImage?> GetSummonerSpellIcon(int spellId, CancellationToken cancellation = default)
    {
        if (spellId <= 0)
            return null;

        Task<Dictionary<int, string>?> mapTask;
        lock (_summonerSpellLock)
        {
            if (_summonerSpellMapTask is null)
                _summonerSpellMapTask = DownloadSummonerSpellMapAsync();

            mapTask = _summonerSpellMapTask;
        }

        var summonerMap = await mapTask.WaitAsync(cancellation);
        if (summonerMap is null || !summonerMap.TryGetValue(spellId, out string? spellImageFile))
            return null;

        string cacheKey = $"summoner:{spellId}";
        string url = $"{DataDragonVersion}/img/spell/{spellImageFile}";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return await task.WaitAsync(cancellation);
    }

    public async Task<BitmapImage?> GetRuneIcon(int runeId, CancellationToken cancellation = default)
    {
        if (runeId <= 0)
            return null;

        Task<Dictionary<int, string>?> mapTask;
        lock (_runeIconLock)
        {
            if (_runeIconMapTask is null)
                _runeIconMapTask = DownloadRuneIconMapAsync();

            mapTask = _runeIconMapTask;
        }

        var runeMap = await mapTask.WaitAsync(cancellation);
        if (runeMap is null || !runeMap.TryGetValue(runeId, out string? runeIconPath))
            return null;

        string cacheKey = $"rune:{runeId}";
        string url = $"img/{runeIconPath}";
        var task = _cache.GetOrAdd(cacheKey, _ => DownloadImageAsync(cacheKey, url));
        return await task.WaitAsync(cancellation);
    }

    private async Task<BitmapImage?> DownloadImageAsync(string cacheKey, string relativeUrl)
    {
        try
        {
            var bytes = await _httpClient.GetByteArrayAsync(relativeUrl);

            var image = new BitmapImage();
            using (var stream = new MemoryStream(bytes))
            {
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or NotSupportedException or IOException)
        {
            _cache.TryRemove(cacheKey, out _);
            return null;
        }
    }

    private async Task<Dictionary<string, string>?> DownloadAbilityPathsAsync(string championName)
    {
        try
        {
            string url = $"{DataDragonVersion}/data/en_US/champion/{Uri.EscapeDataString(championName)}.json";
            string json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);
            var dataElement = document.RootElement.GetProperty("data");

            JsonElement championElement;
            if (!dataElement.TryGetProperty(championName, out championElement))
            {
                bool found = false;
                foreach (var property in dataElement.EnumerateObject())
                {
                    championElement = property.Value;
                    found = true;
                    break;
                }

                if (!found)
                    return null;
            }

            var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            string? passiveFile = championElement.GetProperty("passive").GetProperty("image").GetProperty("full").GetString();
            if (!string.IsNullOrWhiteSpace(passiveFile))
                paths["P"] = $"img/passive/{passiveFile}";

            var spells = championElement.GetProperty("spells");
            string[] spellKeys = ["Q", "W", "E", "R"];

            for (int i = 0; i < spellKeys.Length && i < spells.GetArrayLength(); i++)
            {
                string? spellFile = spells[i].GetProperty("image").GetProperty("full").GetString();
                if (!string.IsNullOrWhiteSpace(spellFile))
                    paths[spellKeys[i]] = $"img/spell/{spellFile}";
            }

            return paths;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            _abilityPathCache.TryRemove(championName, out _);
            return null;
        }
    }

    private async Task<Dictionary<int, string>?> DownloadSummonerSpellMapAsync()
    {
        try
        {
            string url = $"{DataDragonVersion}/data/en_US/summoner.json";
            string json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);
            var dataElement = document.RootElement.GetProperty("data");

            var map = new Dictionary<int, string>();

            foreach (var spellProperty in dataElement.EnumerateObject())
            {
                string? keyString = spellProperty.Value.GetProperty("key").GetString();
                string? imageFile = spellProperty.Value.GetProperty("image").GetProperty("full").GetString();

                if (int.TryParse(keyString, out int spellKey) && !string.IsNullOrWhiteSpace(imageFile))
                    map[spellKey] = imageFile;
            }

            return map;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            lock (_summonerSpellLock)
            {
                _summonerSpellMapTask = null;
            }
            return null;
        }
    }

    private async Task<Dictionary<int, string>?> DownloadRuneIconMapAsync()
    {
        try
        {
            string url = $"{DataDragonVersion}/data/en_US/runesReforged.json";
            string json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);
            var map = new Dictionary<int, string>();

            foreach (var tree in document.RootElement.EnumerateArray())
            {
                int treeId = tree.GetProperty("id").GetInt32();
                string? treeIcon = tree.GetProperty("icon").GetString();
                if (!string.IsNullOrWhiteSpace(treeIcon))
                    map[treeId] = treeIcon;

                foreach (var slot in tree.GetProperty("slots").EnumerateArray())
                {
                    foreach (var rune in slot.GetProperty("runes").EnumerateArray())
                    {
                        int runeId = rune.GetProperty("id").GetInt32();
                        string? runeIcon = rune.GetProperty("icon").GetString();
                        if (!string.IsNullOrWhiteSpace(runeIcon))
                            map[runeId] = runeIcon;
                    }
                }
            }

            return map;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            lock (_runeIconLock)
            {
                _runeIconMapTask = null;
            }
            return null;
        }
    }

    private async Task<Dictionary<string, string>> DownloadRankIconMapAsync()
    {
        try
        {
            string url = $"{DataDragonVersion}/data/ranked-tier-icons.json";
            string json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);
            var dataElement = document.RootElement.GetProperty("data");

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var tierProperty in dataElement.EnumerateObject())
            {
                string? imagePath = tierProperty.Value.GetString();
                if (!string.IsNullOrWhiteSpace(imagePath))
                    map[tierProperty.Name] = imagePath;
            }

            return map.Count > 0 ? map : FallbackRankIconPaths;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return FallbackRankIconPaths;
        }
    }

    public void Dispose() => _httpClient.Dispose();
}
