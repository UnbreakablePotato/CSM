using csm.Server.Data;
using csm.Server.DTO;
using csm.Server.Riot;
using Microsoft.EntityFrameworkCore;

namespace csm.Server.Pipeline
{
    public class DelayedDBWorker : BackgroundService
    {
        private readonly SharedQueue _sharedQueue;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly RiotService _riotService;

        public DelayedDBWorker(SharedQueue sharedQueue, RiotService riotService, IServiceScopeFactory serviceScopeFactory)
        {
            _sharedQueue = sharedQueue;
            _riotService = riotService;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var ladderData in _sharedQueue.LadderChannel.Reader.ReadAllAsync(stoppingToken))
            {
                if (ladderData.ladder.Entries == null || ladderData.ladder.Entries.Count == 0)
                {
                    continue;
                }

                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var fetchedAt = DateTime.UtcNow;

                    var topEntries = ladderData.ladder.Entries
                        .OrderByDescending(x => x.LeaguePoints)
                        .Take(50)
                        .ToList();

                    var puuids = new List<string>();
                    foreach (var entry in topEntries)
                    {
                        puuids.Add(entry.Puuid);
                    }

                    var knownSummoners = await dbContext.Summoners
                        .AsNoTracking()
                        .Where(x => puuids.Contains(x.Puuid))
                        .ToDictionaryAsync(x => x.Puuid, stoppingToken);

                    var ladder = new Models.Ladder
                    {
                        Server = ladderData.region.Trim().ToLowerInvariant(),
                        Tier = ladderData.ladder.Tier,
                        Queue = ladderData.ladder.Queue,
                        FetchedAt = fetchedAt
                    };

                    var entriesToEnrich = new List<Models.LadderEntry>();

                    foreach (var entry in topEntries)
                    {
                        var ladderEntry = new Models.LadderEntry
                        {
                            Puuid = entry.Puuid,
                            LeaguePoints = entry.LeaguePoints,
                            Wins = entry.Wins,
                            Losses = entry.Losses,
                            HotStreak = entry.HotStreak,
                            Veteran = entry.Veteran,
                            FreshBlood = entry.FreshBlood,
                            Inactive = entry.Inactive,
                            FetchedAt = fetchedAt
                        };

                        if (knownSummoners.TryGetValue(entry.Puuid, out var knownSummoner))
                        {
                            if (!string.IsNullOrEmpty(knownSummoner.GameName))
                            {
                                ladderEntry.GameName = knownSummoner.GameName;
                                ladderEntry.TagLine = knownSummoner.TagLine;
                            }

                            if (knownSummoner.ProfileIcon > 0)
                            {
                                ladderEntry.ProfileIconId = knownSummoner.ProfileIcon;
                            }
                        }

                        ladder.Entries.Add(ladderEntry);

                        if (string.IsNullOrEmpty(ladderEntry.GameName) || ladderEntry.ProfileIconId == 0)
                        {
                            entriesToEnrich.Add(ladderEntry);
                        }
                    }

                    dbContext.Ladders.Add(ladder);
                    await dbContext.SaveChangesAsync(stoppingToken);
                    Console.WriteLine($"Saved initial top {ladder.Entries.Count} ladder for {ladder.Server}. Enriching {entriesToEnrich.Count} missing entries...");

                    int updatedSinceSave = 0;

                    foreach (var entry in entriesToEnrich)
                    {
                        if (stoppingToken.IsCancellationRequested)
                        {
                            return;
                        }

                        try
                        {
                            bool changed = false;

                            if (string.IsNullOrEmpty(entry.GameName))
                            {
                                var accountInfo = await _riotService.GetAccountInfoAsync(ladderData.region, entry.Puuid);

                                if (accountInfo == null)
                                {
                                    Console.WriteLine($"Account info not found for puuid: {entry.Puuid}");
                                }
                                else
                                {
                                    entry.GameName = accountInfo.GameName;
                                    entry.TagLine = accountInfo.TagLine;
                                    changed = true;
                                }
                            }

                            if (entry.ProfileIconId == 0)
                            {
                                var summonerInfo = await _riotService.GetSummonerAsync(ladderData.region, entry.Puuid);

                                if (summonerInfo == null)
                                {
                                    Console.WriteLine($"Summoner info not found for puuid: {entry.Puuid}");
                                }
                                else
                                {
                                    entry.ProfileIconId = summonerInfo.profileIconId;
                                    changed = true;
                                }
                            }

                            if (changed)
                            {
                                updatedSinceSave++;
                            }

                            if (updatedSinceSave >= 10)
                            {
                                await dbContext.SaveChangesAsync(stoppingToken);
                                updatedSinceSave = 0;
                            }
                        }
                        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                        {
                            return;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error occurred while processing ladder entry: {ex.Message}");
                        }
                    }

                    if (updatedSinceSave > 0)
                    {
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }

                    Console.WriteLine($"Finished enriching ladder for {ladder.Server}.");
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error occurred while saving ladder: {ex.Message}");
                }
            }
        }
    }
}
