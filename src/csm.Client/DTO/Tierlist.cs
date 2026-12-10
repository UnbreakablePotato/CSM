using System;
using System.Collections.Generic;
using System.Text;

namespace csm.Client.DTO
{
    public class Tierlist
    {
        public List<TierListRow> TierlistCollection { get; set; } = new();
    }

    public class TierListRow
    {
        public int Rank { get; set; }

        public string ChampionName { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public double Winrate { get; set; }

        public double Pickrate { get; set; }

        public double TotalGames { get; set; }
    }
}
