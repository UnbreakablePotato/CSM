using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;

namespace csm.Client.DTO
{
    public class Entry
    {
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
        public string? profileIconUrl { get; set; }
    }
    public class Ladder
    {
        public string? Server { get; set; }
        public string? Tier { get; set; }
        public string? Queue { get; set; }
        public List<Entry>? Entries { get; set; }
    }
}
