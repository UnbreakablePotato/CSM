using csm.Client.DTO;
using csm.Client.ViewModel;

namespace csm.Client.Tests
{
    public class RowFormattingTests
    {
        private static Entry CreateDummyEntry()
        {
            return new Entry
            {
                Puuid = "test-puuid",
                LeaguePoints = 500,
                Wins = 10,
                Losses = 5,
                HotStreak = false,
                Veteran = false,
                FreshBlood = false,
                Inactive = false
            };
        }

        [Theory]
        [InlineData("TOP", "Top")]
        [InlineData("JUNGLE", "Jungle")]
        [InlineData("MIDDLE", "Mid")]
        [InlineData("MID", "Mid")]
        [InlineData("BOTTOM", "Bot")]
        [InlineData("UTILITY", "Support")]
        [InlineData("INVALID", "")]
        [InlineData("", "")]
        [InlineData("   ", "")]
        public void MatchHistoryRow_PositionDisplay_FormatsPositionCorrectly(string rawPosition, string expectedDisplay)
        {
            var row = new MatchHistoryRow { Position = rawPosition };

            Assert.Equal(expectedDisplay, row.PositionDisplay);
        }

        [Fact]
        public void MatchHistoryRow_KdaDisplay_WhenDeathsAreZero_ReturnsPerfectKda()
        {
            var row = new MatchHistoryRow
            {
                Kills = 6,
                Deaths = 0,
                Assists = 4,
                Kda = 10
            };

            Assert.Equal("Perfect KDA", row.KdaDisplay);
        }

        [Fact]
        public void MatchHistoryRow_KdaDisplay_WhenDeathsArePositive_ReturnsFormattedRatio()
        {
            var row = new MatchHistoryRow
            {
                Kills = 5,
                Deaths = 2,
                Assists = 2,
                Kda = 3.5
            };

            string expected = $"{3.5:F2}:1 KDA";
            Assert.Equal(expected, row.KdaDisplay);
        }

        [Fact]
        public void MatchHistoryRow_OutcomeText_MatchesWinFlag()
        {
            var winRow = new MatchHistoryRow { Win = true };
            var lossRow = new MatchHistoryRow { Win = false };

            Assert.Equal("Victory", winRow.OutcomeText);
            Assert.Equal("Defeat", lossRow.OutcomeText);
        }

        [Fact]
        public void LeaderboardRow_WinRate_WhenNoGamesPlayed_ReturnsZero()
        {
            var row = new LeaderboardRow
            {
                Wins = 0,
                Losses = 0,
                Entry = CreateDummyEntry()
            };

            Assert.Equal(0, row.WinRate);
            Assert.Equal(0, row.GamesPlayed);
        }

        [Fact]
        public void LeaderboardRow_WinRate_CalculatesRatioCorrectly()
        {
            var row = new LeaderboardRow
            {
                Wins = 6,
                Losses = 4,
                Entry = CreateDummyEntry()
            };

            Assert.Equal(0.6, row.WinRate, precision: 4);
            Assert.Equal(10, row.GamesPlayed);
        }

        [Fact]
        public void LeaderboardRow_SummonerName_IncludesTagOnlyWhenPresent()
        {
            var withTag = new LeaderboardRow
            {
                GameName = "Caps",
                TagLine = "EUW",
                Entry = CreateDummyEntry()
            };

            var withoutTag = new LeaderboardRow
            {
                GameName = "Caps",
                TagLine = string.Empty,
                Entry = CreateDummyEntry()
            };

            Assert.Equal("Caps#EUW", withTag.SummonerName);
            Assert.Equal("Caps", withoutTag.SummonerName);
        }
    }
}
