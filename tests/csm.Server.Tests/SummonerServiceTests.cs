using csm.Server.Data;
using csm.Server.Models;
using csm.Server.Services;
using Microsoft.EntityFrameworkCore;

namespace csm.Server.Tests
{
    public class SummonerServiceTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetSummonerProfileAsync_WhenSummonerDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var service = new SummonerService(context);

            var result = await service.GetSummonerProfileAsync("euw", "GhostPlayer", "EUW");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetSummonerProfileAsync_NormalizesRegionAliasAndCalculatesWinrate()
        {
            using var context = CreateDbContext();
            context.Summoners.Add(new Summoner
            {
                Puuid = "puuid-abc",
                Server = "euw1",
                GameName = "Faker",
                TagLine = "EUW",
                ProfileIcon = 29,
                SummonerLevel = 250,
                Tier = "CHALLENGER",
                Rank = "I",
                LeaguePoints = 1200,
                Wins = 60,
                Losses = 40
            });
            context.Participants.Add(new Participant
            {
                MatchId = "EUW1_1001",
                Puuid = "puuid-abc",
                ChampionId = 103,
                ChampionName = "Ahri",
                IndividualPosition = "MIDDLE",
                Kills = 8,
                Deaths = 2,
                Assists = 6,
                Win = true,
                TotalMinionsKilled = 180,
                neutralMinionsKilled = 12
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var service = new SummonerService(context);

            var profile = await service.GetSummonerProfileAsync("EUW", "Faker", "EUW");

            Assert.NotNull(profile);
            Assert.Equal("euw1", profile.Server);
            Assert.Equal(60.0, profile.Winrate);
            Assert.Equal(7.0, profile.Kda);
            Assert.Single(profile.MostPlayedChampions);
            Assert.Single(profile.PreviousMatches);
            Assert.Equal(192, profile.PreviousMatches[0].Cs);
        }

        [Fact]
        public async Task GetOverallKdaAsync_WhenNoParticipants_ReturnsZero()
        {
            using var context = CreateDbContext();
            var service = new SummonerService(context);

            double kda = await service.GetOverallKdaAsync("unknown-puuid");

            Assert.Equal(0, kda);
        }

        [Fact]
        public async Task GetOverallKdaAsync_WhenDeathsAreZero_ReturnsKillsPlusAssists()
        {
            using var context = CreateDbContext();
            context.Participants.Add(new Participant
            {
                MatchId = "EUW1_2001",
                Puuid = "puuid-perfect",
                Kills = 7,
                Deaths = 0,
                Assists = 5
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var service = new SummonerService(context);

            double kda = await service.GetOverallKdaAsync("puuid-perfect");

            Assert.Equal(12, kda);
        }

        [Fact]
        public async Task GetOverallKdaAsync_CalculatesRoundedKda()
        {
            using var context = CreateDbContext();
            context.Participants.AddRange(
                new Participant { MatchId = "EUW1_3001", Puuid = "puuid-kda", Kills = 6, Deaths = 2, Assists = 4 },
                new Participant { MatchId = "EUW1_3002", Puuid = "puuid-kda", Kills = 4, Deaths = 1, Assists = 0 }
            );
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var service = new SummonerService(context);

            double kda = await service.GetOverallKdaAsync("puuid-kda");

            // Total: (10 kills + 4 assists) / 3 deaths = 4.666... -> 4.67
            Assert.Equal(4.67, kda);
        }

        [Fact]
        public async Task GetMostPlayedChampionsAsync_OrdersByGamesPlayedThenWins()
        {
            using var context = CreateDbContext();
            string puuid = "puuid-champs";

            context.Participants.AddRange(
                new Participant { MatchId = "M1", Puuid = puuid, ChampionId = 1, ChampionName = "Annie", Win = false },
                new Participant { MatchId = "M2", Puuid = puuid, ChampionId = 1, ChampionName = "Annie", Win = false },
                new Participant { MatchId = "M3", Puuid = puuid, ChampionId = 2, ChampionName = "Olaf", Win = true },
                new Participant { MatchId = "M4", Puuid = puuid, ChampionId = 2, ChampionName = "Olaf", Win = true },
                new Participant { MatchId = "M5", Puuid = puuid, ChampionId = 3, ChampionName = "Ahri", Win = true },
                new Participant { MatchId = "M6", Puuid = puuid, ChampionId = 3, ChampionName = "Ahri", Win = false },
                new Participant { MatchId = "M7", Puuid = puuid, ChampionId = 3, ChampionName = "Ahri", Win = true }
            );
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var service = new SummonerService(context);

            var result = await service.GetMostPlayedChampionsAsync(puuid);

            Assert.Equal(3, result.Count);
            Assert.Equal("Ahri", result[0].ChampionName);  // 3 games
            Assert.Equal("Olaf", result[1].ChampionName);  // 2 games, 2 wins
            Assert.Equal("Annie", result[2].ChampionName); // 2 games, 0 wins
        }
    }
}
