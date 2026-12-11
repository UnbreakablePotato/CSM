using csm.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace csm.Server.Services
{
    public class BuildService
    {
        private readonly AppDbContext _context;

        public BuildService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DTO.Build?> GetBuildAsync(string champion, CancellationToken stoppingToken = default)
        {
            var build = await _context.Builds
                .AsNoTracking()
                .Where(x => x.ChampionName == champion)
                .OrderByDescending(x => x.GamesPlayed)
                .ThenByDescending(x => x.Winrate)
                .ToListAsync(stoppingToken);

            if (build.Count == 0)
            {
                return null;
            }

            var selectedBuild = build[0];

            var champGames = build.Sum(x => x.GamesPlayed);

            var pickrate = selectedBuild.GamesPlayed / (double)champGames * 100;

            var winrate = selectedBuild.Wins / (double)selectedBuild.GamesPlayed * 100;

            return new DTO.Build
            {
                ChampionName = selectedBuild.ChampionName!,
                Position = selectedBuild.Position!,
                Item0 = selectedBuild.Item0,
                Item1 = selectedBuild.Item1,
                Item2 = selectedBuild.Item2,
                Item3 = selectedBuild.Item3,
                Item4 = selectedBuild.Item4,
                Item5 = selectedBuild.Item5,
                Item6 = selectedBuild.Item6,
                PrimaryStyle = selectedBuild.PrimaryStyle,
                Perk1 = selectedBuild.Perk1,
                Perk2 = selectedBuild.Perk2,
                Perk3 = selectedBuild.Perk3,
                Perk4 = selectedBuild.Perk4,
                SecondaryStyle = selectedBuild.SecondaryStyle,
                SubPerk1 = selectedBuild.SubPerk1,
                SubPerk2 = selectedBuild.SubPerk2,
                Defense = selectedBuild.Defense,
                Flex = selectedBuild.Flex,
                Offense = selectedBuild.Offense,
                Spell1 = selectedBuild.Spell1,
                Spell2 = selectedBuild.Spell2,
                Winrate = Math.Round(winrate, 2),
                Pickrate = Math.Round(pickrate, 2),
                GamesPlayed = selectedBuild.GamesPlayed
            };
        }

        public async Task<DTO.Build?> GetBuildAsync(string champion, string position, CancellationToken stoppingToken = default)
        {
            var build = await _context.Builds
                .AsNoTracking()
                .Where(x => x.ChampionName == champion && x.Position == position)
                .OrderByDescending(x => x.GamesPlayed)
                .ThenByDescending(x => x.Winrate)
                .ToListAsync();

            if (build.Count == 0)
            {
                return null;
            }

            var selectedBuild = build[0];

            var champGames = build.Sum(x => x.GamesPlayed);

            var pickrate = selectedBuild.GamesPlayed / (double)champGames * 100;

            var winrate = selectedBuild.Wins / (double)selectedBuild.GamesPlayed * 100;

            return new DTO.Build
            {
                ChampionName = selectedBuild.ChampionName!,
                Position = selectedBuild.Position!,
                Item0 = selectedBuild.Item0,
                Item1 = selectedBuild.Item1,
                Item2 = selectedBuild.Item2,
                Item3 = selectedBuild.Item3,
                Item4 = selectedBuild.Item4,
                Item5 = selectedBuild.Item5,
                Item6 = selectedBuild.Item6,
                PrimaryStyle = selectedBuild.PrimaryStyle,
                Perk1 = selectedBuild.Perk1,
                Perk2 = selectedBuild.Perk2,
                Perk3 = selectedBuild.Perk3,
                Perk4 = selectedBuild.Perk4,
                SecondaryStyle = selectedBuild.SecondaryStyle,
                SubPerk1 = selectedBuild.SubPerk1,
                SubPerk2 = selectedBuild.SubPerk2,
                Defense = selectedBuild.Defense,
                Flex = selectedBuild.Flex,
                Offense = selectedBuild.Offense,
                Spell1 = selectedBuild.Spell1,
                Spell2 = selectedBuild.Spell2,
                Winrate = Math.Round(winrate, 2),
                Pickrate = Math.Round(pickrate, 2),
                GamesPlayed = selectedBuild.GamesPlayed
            };
        }

        public async Task<DTO.Build?> GetSpecificTierBuildAsync(string champion, string tier, string position, CancellationToken stoppingToken = default)
        {
            var build = await _context.Builds
                .AsNoTracking()
                .Where(x => x.Tier == tier && x.ChampionName == champion && x.Position == position)
                .OrderByDescending(x => x.GamesPlayed)
                .ThenByDescending(x => x.Winrate)
                .ToListAsync();
            if (build.Count == 0)
            {
                return null;
            }
            var selectedBuild = build[0];

            if (selectedBuild == null)
            {
                return null;
            }

            var pickrate = selectedBuild.GamesPlayed / (double)await _context.Builds.SumAsync(x => x.GamesPlayed) * 100;

            var winrate = selectedBuild.Wins / (double)selectedBuild.GamesPlayed * 100;

            return new DTO.Build
            {
                ChampionName = selectedBuild.ChampionName!,
                Tier = selectedBuild.Tier!,
                Position = selectedBuild.Position!,
                Item0 = selectedBuild.Item0,
                Item1 = selectedBuild.Item1,
                Item2 = selectedBuild.Item2,
                Item3 = selectedBuild.Item3,
                Item4 = selectedBuild.Item4,
                Item5 = selectedBuild.Item5,
                Item6 = selectedBuild.Item6,
                PrimaryStyle = selectedBuild.PrimaryStyle,
                Perk1 = selectedBuild.Perk1,
                Perk2 = selectedBuild.Perk2,
                Perk3 = selectedBuild.Perk3,
                Perk4 = selectedBuild.Perk4,
                SecondaryStyle = selectedBuild.SecondaryStyle,
                SubPerk1 = selectedBuild.SubPerk1,
                SubPerk2 = selectedBuild.SubPerk2,
                Defense = selectedBuild.Defense,
                Flex = selectedBuild.Flex,
                Offense = selectedBuild.Offense,
                Spell1 = selectedBuild.Spell1,
                Spell2 = selectedBuild.Spell2,
                Winrate = Math.Round(winrate, 2),
                Pickrate = Math.Round(pickrate, 2),
                GamesPlayed = selectedBuild.GamesPlayed
            };
        }
    }
}
