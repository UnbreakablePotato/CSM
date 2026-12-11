using csm.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace csm.Server.Services
{
    public class LadderService
    {
        private readonly AppDbContext _context;

        public LadderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DTO.Ladder?> GetLadderAsync(CancellationToken cancellationToken = default)
        {
            var ladder = await _context.Ladders
                .AsNoTracking()
                .Include(x => x.Entries)
                .OrderByDescending(x => x.FetchedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (ladder == null)
            {
                return null;
            }

            var entries = new List<DTO.Entries>();

            foreach (var entry in ladder.Entries.OrderByDescending(x => x.LeaguePoints))
            {
                entries.Add(new DTO.Entries
                {
                    GameName = entry.GameName,
                    TagLine = entry.TagLine,
                    Puuid = entry.Puuid,
                    LeaguePoints = entry.LeaguePoints,
                    Wins = entry.Wins,
                    Losses = entry.Losses,
                    HotStreak = entry.HotStreak,
                    Veteran = entry.Veteran,
                    FreshBlood = entry.FreshBlood,
                    Inactive = entry.Inactive,
                    ProfileIconId = entry.ProfileIconId
                });
            }

            return new DTO.Ladder
            {
                Server = ladder.Server,
                Tier = ladder.Tier,
                Queue = ladder.Queue,
                Entries = entries
            };
        }

        public async Task<DTO.Ladder?> GetLadderByServerAsync(string server, CancellationToken cancellationToken = default)
        {
            string normalizedServer = server.Trim().ToLowerInvariant();

            var ladder = await _context.Ladders
                .AsNoTracking()
                .Include(x => x.Entries)
                .Where(x => x.Server == normalizedServer)
                .OrderByDescending(x => x.FetchedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (ladder == null)
            {
                return null;
            }

            var entries = new List<DTO.Entries>();

            foreach (var entry in ladder.Entries.OrderByDescending(x => x.LeaguePoints))
            {
                entries.Add(new DTO.Entries
                {
                    GameName = entry.GameName,
                    TagLine = entry.TagLine,
                    Puuid = entry.Puuid,
                    LeaguePoints = entry.LeaguePoints,
                    Wins = entry.Wins,
                    Losses = entry.Losses,
                    HotStreak = entry.HotStreak,
                    Veteran = entry.Veteran,
                    FreshBlood = entry.FreshBlood,
                    Inactive = entry.Inactive,
                    ProfileIconId = entry.ProfileIconId
                });
            }

            return new DTO.Ladder
            {
                Server = ladder.Server,
                Tier = ladder.Tier,
                Queue = ladder.Queue,
                Entries = entries
            };
        }
    }
}
