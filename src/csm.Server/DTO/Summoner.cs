namespace csm.Server.DTO
{
    public class Summoner
    {
        public int profileIconId { get; set; }

        public long revisionDate { get; set; }

        public string puuid { get; set; } = string.Empty;

        public long summonerLevel { get; set; }
    }
}
