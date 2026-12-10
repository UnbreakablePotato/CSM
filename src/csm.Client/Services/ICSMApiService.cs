using csm.Client.DTO;

namespace csm.Client.Services;

public interface ICSMApiService
{
    Task<Tierlist?> GetTierlistAsync(CancellationToken cancellationToken = default);
    Task<Tierlist?> GetSpecificTierlistAsync(string position, CancellationToken cancellationToken = default);

    Task<Build?> GetBuildAsync(string championName, string position, CancellationToken cancellationToken = default);

    Task<Build?> GetSpecificRankBuildAsync(string championName, string position, int tier, CancellationToken cancellationToken = default);

    Task<Ladder?> GetLeaderboardAsync(CancellationToken cancellationToken = default);

    Task<Ladder?> GetServerSpecificLeaderboardAsync(string server, CancellationToken cancellationToken = default);

    Task<SummonerProfileDto?> GetSummonerProfileAsync(string server, string gameName, string tagLine, CancellationToken cancellationToken = default);
}
