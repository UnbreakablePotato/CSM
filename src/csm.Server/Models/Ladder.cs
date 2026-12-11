namespace csm.Server.Models
{
    public class Ladder
    {
        public int Id { get; set; }
        public string Server { get; set; } = string.Empty;
        public string? Tier { get; set; }
        public string? Queue { get; set; }
        public List<LadderEntry> Entries { get; set; } = new();

        public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    }

    public class LadderEntry
    {
        public int Id { get; set; }
        public int LadderId { get; set; }
        public Ladder? Ladder { get; set; }
        public string? GameName { get; set; }
        public string? TagLine { get; set; }
        public required string Puuid { get; set; }
        public required int LeaguePoints { get; set; }
        public required int Wins { get; set; }
        public required int Losses { get; set; }
        public required bool HotStreak { get; set; }
        public required bool Veteran { get; set; }
        public required bool FreshBlood { get; set; }
        public required bool Inactive { get; set; }
        public int ProfileIconId { get; set; } = 0;
        public DateTime FetchedAt { get; set; } = DateTime.UtcNow;
    }
}
