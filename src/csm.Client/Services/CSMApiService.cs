using csm.Client.DTO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;

namespace csm.Client.Services;

public class CSMApiService : ICSMApiService
{
    private readonly HttpClient _httpClient;

    public CSMApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DTO.Tierlist?> GetTierlistAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/v1/tierlist/", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Tierlist>(cancellationToken: cancellationToken);
    }

    public async Task<DTO.Tierlist?> GetSpecificTierlistAsync(string position, CancellationToken cancellationToken = default)
    {
        var encodedPosition = Uri.EscapeDataString(position);
        using var response = await _httpClient.GetAsync($"api/v1/tierlist/{encodedPosition}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Tierlist>(cancellationToken: cancellationToken);
    }

    public async Task<Build?> GetBuildAsync(string championName, string position, CancellationToken cancellationToken = default)
    {
        var encodedPosition = Uri.EscapeDataString(position);
        var encodedChampionName = Uri.EscapeDataString(championName);
        using var response = await _httpClient.GetAsync($"api/v1/champions/{encodedChampionName}/{encodedPosition}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Build>(cancellationToken: cancellationToken);
    }

    public async Task<Build?> GetSpecificRankBuildAsync(string championName, string position, int tier, CancellationToken cancellationToken = default)
    {
        var encodedPosition = Uri.EscapeDataString(position);
        var encodedChampionName = Uri.EscapeDataString(championName);
        using var response = await _httpClient.GetAsync($"api/v1/champions/{encodedChampionName}/{encodedPosition}/{tier}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Build>(cancellationToken: cancellationToken);
    }

    public async Task<Ladder?> GetLeaderboardAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("api/v1/ladder/", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Ladder>(cancellationToken: cancellationToken);
    }

    public async Task<Ladder?> GetServerSpecificLeaderboardAsync(string server, CancellationToken cancellationToken = default)
    {
        var encodedServer = Uri.EscapeDataString(server);
        var response = await _httpClient.GetAsync($"api/v1/ladder/{encodedServer}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.Ladder>(cancellationToken: cancellationToken);
    }

    public async Task<SummonerProfileDto?> GetSummonerProfileAsync(string server, string gameName, string tagLine, CancellationToken cancellationToken = default)
    {
        var encodedServer = Uri.EscapeDataString(server);
        var encodedGameName = Uri.EscapeDataString(gameName);
        var encodedTagLine = Uri.EscapeDataString(tagLine);
        using var response = await _httpClient.GetAsync($"api/v1/summoner/{encodedServer}/{encodedGameName}/{encodedTagLine}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DTO.SummonerProfileDto>(cancellationToken: cancellationToken);
    }
}
