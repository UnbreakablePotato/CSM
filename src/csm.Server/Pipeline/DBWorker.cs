using csm.Server.Data;
using csm.Server.DTO;
using csm.Server.Riot;
using Microsoft.EntityFrameworkCore;

namespace csm.Server.Pipeline
{
    /*
     DBWorker should add build, core, and the remaining match data to the database.
     
     Might need to be a background service?
          
     */
    public class DBWorker : BackgroundService
    {
        private readonly SharedQueue _sharedQueue;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly RiotService _riotservice;

        public DBWorker(SharedQueue sharedQueue, IServiceScopeFactory serviceScopeFactory, RiotService riotservice)
        {
            _sharedQueue = sharedQueue;
            _serviceScopeFactory = serviceScopeFactory;
            _riotservice = riotservice;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            

            //var match = await _sharedQueue.MatchDataChannel.Reader.ReadAsync(stoppingToken);

            await foreach (var match in _sharedQueue.MatchDataChannel.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();

                    var dbContext = scope.ServiceProvider
                        .GetRequiredService<AppDbContext>();

                    string matchId = match.matchData.Metadata.MatchId;
                    string platformServer = matchId.Contains('_')
                        ? matchId.Split('_')[0].ToLowerInvariant()
                        : match.region.ToLowerInvariant();

                    // Process match
                    for (int i = 0; i < match.matchData.Info.Participants.Count; i++)
                    {
                        var matchParticipant = match.matchData.Info.Participants[i];

                        var participant = new Models.Participant
                        {
                            MatchId = matchId,
                            Puuid = matchParticipant.Puuid,
                            SummonerName = matchParticipant.RiotIdGameName,
                            SummonerLevel = matchParticipant.SummonerLevel,
                            RiotIdGameName = matchParticipant.RiotIdGameName,
                            RiotIdTagLine = matchParticipant.RiotIdTagline,
                            ProfileIcon = matchParticipant.ProfileIcon,
                            ChampionId = matchParticipant.ChampionId,
                            ChampionName = matchParticipant.ChampionName,
                            ChampionLevel = matchParticipant.ChampionLevel,
                            ChampionExperience = matchParticipant.ChampionExperience,
                            TeamId = matchParticipant.TeamId,
                            IndividualPosition = matchParticipant.IndividualPosition,
                            Lane = matchParticipant.Lane,
                            Role = matchParticipant.Role,
                            Kills = matchParticipant.Kills,
                            Deaths = matchParticipant.Deaths,
                            Assists = matchParticipant.Assists,
                            Win = matchParticipant.Win,
                            GoldEarned = matchParticipant.GoldEarned,
                            GoldSpent = matchParticipant.GoldSpent,
                            TotalMinionsKilled = matchParticipant.TotalMinionsKilled,
                            TotalDamageDealt = matchParticipant.TotalDamageDealt,
                            TotalDamageDealtToChampions = matchParticipant.TotalDamageDealtToChampions,
                            TotalDamageTaken = matchParticipant.TotalDamageTaken,
                            DamageSelfMitigated = matchParticipant.DamageSelfMitigated,
                            TotalHeal = matchParticipant.TotalHeal,
                            VisionScore = matchParticipant.VisionScore,
                            WardsPlaced = matchParticipant.WardsPlaced,
                            WardsKilled = matchParticipant.WardsKilled,
                            Item0 = matchParticipant.Item0,
                            Item1 = matchParticipant.Item1,
                            Item2 = matchParticipant.Item2,
                            Item3 = matchParticipant.Item3,
                            Item4 = matchParticipant.Item4,
                            Item5 = matchParticipant.Item5,
                            Item6 = matchParticipant.Item6,
                            SummonerSpell1Id = matchParticipant.Summoner1Id,
                            SummonerSpell2Id = matchParticipant.Summoner2Id
                        };

                        string tier = "UNRANKED";

                        if (!string.IsNullOrEmpty(matchParticipant.Puuid))
                        {
                            var existingSummoner = await dbContext.Summoners
                                .FirstOrDefaultAsync(x => x.Puuid == matchParticipant.Puuid, stoppingToken);

                            bool needsLeagueRefresh = existingSummoner == null ||
                                existingSummoner.LastUpdated < DateTime.UtcNow.AddHours(-24);

                            if (needsLeagueRefresh)
                            {
                                LeagueEntryDTO? entry = await _riotservice.GetLEDTO(match.region, matchParticipant.Puuid);

                                if (existingSummoner == null)
                                {
                                    var summoner = new Models.Summoner
                                    {
                                        Puuid = matchParticipant.Puuid,
                                        Server = platformServer,
                                        GameName = matchParticipant.RiotIdGameName,
                                        TagLine = matchParticipant.RiotIdTagline,
                                        ProfileIcon = matchParticipant.ProfileIcon,
                                        SummonerLevel = matchParticipant.SummonerLevel,
                                        Tier = entry?.Tier ?? "UNRANKED",
                                        Rank = entry?.Rank ?? string.Empty,
                                        LeaguePoints = entry?.LeaguePoints ?? 0,
                                        Wins = entry?.Wins ?? 0,
                                        Losses = entry?.Losses ?? 0,
                                        LastUpdated = DateTime.UtcNow
                                    };

                                    dbContext.Summoners.Add(summoner);
                                    tier = summoner.Tier;
                                }
                                else
                                {
                                    existingSummoner.Server = platformServer;
                                    existingSummoner.GameName = matchParticipant.RiotIdGameName;
                                    existingSummoner.TagLine = matchParticipant.RiotIdTagline;
                                    existingSummoner.ProfileIcon = matchParticipant.ProfileIcon;
                                    existingSummoner.SummonerLevel = matchParticipant.SummonerLevel;
                                    existingSummoner.Tier = entry?.Tier ?? existingSummoner.Tier;
                                    existingSummoner.Rank = entry?.Rank ?? existingSummoner.Rank;
                                    existingSummoner.LeaguePoints = entry?.LeaguePoints ?? existingSummoner.LeaguePoints;
                                    existingSummoner.Wins = entry?.Wins ?? existingSummoner.Wins;
                                    existingSummoner.Losses = entry?.Losses ?? existingSummoner.Losses;
                                    existingSummoner.LastUpdated = DateTime.UtcNow;
                                    tier = existingSummoner.Tier;
                                }
                            }
                            else
                            {
                                existingSummoner!.Server = platformServer;
                                existingSummoner.GameName = matchParticipant.RiotIdGameName;
                                existingSummoner.TagLine = matchParticipant.RiotIdTagline;
                                existingSummoner.ProfileIcon = matchParticipant.ProfileIcon;
                                existingSummoner.SummonerLevel = matchParticipant.SummonerLevel;
                                tier = existingSummoner.Tier;
                            }
                        }

                        dbContext.Participants.Add(participant);

                        var styles = matchParticipant.Perks.Styles;
                        if (styles.Count >= 2 && styles[0].Selections.Count >= 4 && styles[1].Selections.Count >= 2)
                        {
                            int championId = matchParticipant.ChampionId;
                            string? position = matchParticipant.IndividualPosition;
                            int item0 = matchParticipant.Item0;
                            int item1 = matchParticipant.Item1;
                            int item2 = matchParticipant.Item2;
                            int item3 = matchParticipant.Item3;
                            int item4 = matchParticipant.Item4;
                            int item5 = matchParticipant.Item5;
                            int item6 = matchParticipant.Item6;
                            int spell1 = matchParticipant.Summoner1Id;
                            int spell2 = matchParticipant.Summoner2Id;
                            int primaryStyle = styles[0].Style;
                            int perk1 = styles[0].Selections[0].Perk;
                            int perk2 = styles[0].Selections[1].Perk;
                            int perk3 = styles[0].Selections[2].Perk;
                            int perk4 = styles[0].Selections[3].Perk;
                            int secondaryStyle = styles[1].Style;
                            int subPerk1 = styles[1].Selections[0].Perk;
                            int subPerk2 = styles[1].Selections[1].Perk;
                            int defense = matchParticipant.Perks.StatPerks.Defense;
                            int flex = matchParticipant.Perks.StatPerks.Flex;
                            int offense = matchParticipant.Perks.StatPerks.Offense;
                            int winIncrement = matchParticipant.Win ? 1 : 0;

                            var existingBuild = dbContext.Builds.Local.FirstOrDefault(x =>
                                x.ChampionId == championId &&
                                x.Tier == tier &&
                                x.Position == position &&
                                x.Item0 == item0 &&
                                x.Item1 == item1 &&
                                x.Item2 == item2 &&
                                x.Item3 == item3 &&
                                x.Item4 == item4 &&
                                x.Item5 == item5 &&
                                x.Item6 == item6 && 
                                x.Spell1 == spell1 &&
                                x.Spell2 == spell2 &&
                                x.PrimaryStyle == primaryStyle &&
                                x.Perk1 == perk1 &&
                                x.Perk2 == perk2 &&
                                x.Perk3 == perk3 &&
                                x.Perk4 == perk4 &&
                                x.SecondaryStyle == secondaryStyle &&
                                x.SubPerk1 == subPerk1 &&
                                x.SubPerk2 == subPerk2 &&
                                x.Defense == defense &&
                                x.Flex == flex &&
                                x.Offense == offense)
                                ?? await dbContext.Builds.FirstOrDefaultAsync(x =>
                                    x.ChampionId == championId &&
                                    x.Position == position &&
                                    x.Tier == tier &&
                                    x.Item0 == item0 &&
                                    x.Item1 == item1 &&
                                    x.Item2 == item2 &&
                                    x.Item3 == item3 &&
                                    x.Item4 == item4 &&
                                    x.Item5 == item5 &&
                                    x.Item6 == item6 &&
                                    x.Spell1 == spell1 &&
                                    x.Spell2 == spell2 &&
                                    x.PrimaryStyle == primaryStyle &&
                                    x.Perk1 == perk1 &&
                                    x.Perk2 == perk2 &&
                                    x.Perk3 == perk3 &&
                                    x.Perk4 == perk4 &&
                                    x.SecondaryStyle == secondaryStyle &&
                                    x.SubPerk1 == subPerk1 &&
                                    x.SubPerk2 == subPerk2 &&
                                    x.Defense == defense &&
                                    x.Flex == flex &&
                                    x.Offense == offense,
                                    stoppingToken);

                            if (existingBuild != null)
                            {
                                existingBuild.GamesPlayed += 1;
                                existingBuild.Wins += winIncrement;
                                existingBuild.Winrate = (double)existingBuild.Wins / existingBuild.GamesPlayed * 100.0;
                            }
                            else
                            {
                                var build = new Models.Build
                                {
                                    ChampionId = championId,
                                    ChampionName = matchParticipant.ChampionName,
                                    ChampionIcon = "",
                                    Position = position,
                                    Tier = tier,
                                    Item0 = item0,
                                    Item1 = item1,
                                    Item2 = item2,
                                    Item3 = item3,
                                    Item4 = item4,
                                    Item5 = item5,
                                    Item6 = item6,
                                    PrimaryStyle = primaryStyle,
                                    Perk1 = perk1,
                                    Perk2 = perk2,
                                    Perk3 = perk3,
                                    Perk4 = perk4,
                                    SecondaryStyle = secondaryStyle,
                                    SubPerk1 = subPerk1,
                                    SubPerk2 = subPerk2,
                                    Defense = defense,
                                    Flex = flex,
                                    Offense = offense,
                                    Spell1 = spell1,
                                    Spell2 = spell2,
                                    GamesPlayed = 1,
                                    Wins = winIncrement,
                                    Winrate = winIncrement * 100.0
                                };

                                dbContext.Builds.Add(build);
                            }
                        }
                    }

                    await dbContext.SaveChangesAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error occurred while executing DBWorker service: {ex.Message}");
                }
            }
        }
    }
}
