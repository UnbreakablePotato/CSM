using csm.Server.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Superpower.Model;

namespace csm.Server.Services
{
    public class TierlistService
    {
        private readonly AppDbContext _context;

        public TierlistService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DTO.Tierlist?> GetTierlistAsync()
        {
            var intermediate = await _context.Builds
                .AsNoTracking()
                .Where(x => x.GamesPlayed > 0 && x.ChampionName != null)
                .GroupBy(x => x.ChampionName)
                .Select(y => new
                {
                    ChampionName = y.Key,
                    TotalGames = y.Sum(x => x.GamesPlayed),
                    Winrate = y.Sum(x => x.Winrate * x.GamesPlayed) / y.Sum(x => x.GamesPlayed),
                })
                .OrderByDescending(x => x.Winrate)
                .ToListAsync();

            if (intermediate == null || intermediate.Count == 0)
            {
                return null;
            }

            var tierlist = new DTO.Tierlist();
            var rank = 1;

            double TotalGames = intermediate.Sum(x => x.TotalGames);

            foreach (var item in intermediate)
            {
                double pickrate = TotalGames > 0 ? Math.Round((double)item.TotalGames / (TotalGames/10) * 100, 1) : 0;
                tierlist.TierlistCollection.Add(new DTO.TierListRow
                {
                    Rank = rank++,
                    ChampionName = item.ChampionName!,
                    Winrate = Math.Round(item.Winrate, 1),
                    Pickrate = pickrate,
                    TotalGames = item.TotalGames
                });
            }

            return tierlist; // Return the constructed tierlist
        }

        public async Task<DTO.Tierlist?> GetSpecificTierlistAsync(string position)
        {
            var intermediate = await _context.Builds
                .AsNoTracking()
                .Where(x => x.Position == position && x.GamesPlayed > 0 && x.ChampionName != null)
                .GroupBy(x => x.ChampionName)
                .Select(y => new
                {
                    ChampionName = y.Key,
                    TotalGames = y.Sum(x => x.GamesPlayed),
                    Winrate = y.Sum(x => x.Winrate * x.GamesPlayed) / y.Sum(x => x.GamesPlayed),
                })
                .OrderByDescending(x => x.Winrate)
                .ToListAsync();

            if (intermediate == null || intermediate.Count == 0)
            {
                return null;
            }

            var tierlist = new DTO.Tierlist();
            var rank = 1;

            double TotalGames = intermediate.Sum(x => x.TotalGames);

            foreach (var item in intermediate)
            {
                // we devide total games by 2 in the pickrate calculation since there are 2 players in a game
                // we just want to know the percentage of games that champion was played in a specific position, not the total number of players that played it
                double pickrate = TotalGames > 0 ? Math.Round((double)item.TotalGames / (TotalGames/2) * 100, 1) : 0; 
                tierlist.TierlistCollection.Add(new DTO.TierListRow
                {
                    Rank = rank++,
                    ChampionName = item.ChampionName!,
                    Position = position,
                    Winrate = Math.Round(item.Winrate, 1),
                    Pickrate = pickrate,
                    TotalGames = item.TotalGames
                });
            }

            return tierlist; // Return the constructed tierlist
        }
    }
}
