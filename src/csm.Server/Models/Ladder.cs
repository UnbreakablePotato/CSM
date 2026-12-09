namespace csm.Server.Models
{
    public class Ladder
    {
        public string? Tier { get; set; }
        public string? Queue { get; set; }
        public List<LadderEntry>? Entries { get; set; }

        public DateTime FecthedAt { get; set; } = DateTime.UtcNow;
    }

    public class LadderEntry
    {
        public string? SummonerName { get; set; }
        public required string Puuid { get; set; }
        public required int LeaguePoints { get; set; }
        public required int Wins { get; set; }
        public required int Losses { get; set; }
        public required bool HotStreak { get; set; }
        public required bool Veteran { get; set; }
        public required bool FreshBlood { get; set; }
        public required bool Inactive { get; set; }
       public required string ProfileIcon { get; set; }
    }
}
