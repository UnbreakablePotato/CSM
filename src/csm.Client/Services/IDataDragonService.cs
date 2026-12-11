using System.Windows.Media.Imaging;

namespace csm.Client.Services;

public interface IDataDragonService
{
    Task<BitmapImage?> GetChampionIconAsync(string championName, CancellationToken cancellationToken = default);
    Task<BitmapImage?> GetChampionAbilityIcon(string championName, string ability, CancellationToken cancellation = default);
    Task<BitmapImage?> GetProfileIcon(int profileIconId, CancellationToken cancellation = default);
    Task<BitmapImage?> GetRankIconAsync(string tier, CancellationToken cancellationToken = default);
    Task<BitmapImage?> GetItemIcon(int itemId, CancellationToken cancellation = default);
    Task<BitmapImage?> GetSummonerSpellIcon(int spellId, CancellationToken cancellation = default);
    Task<BitmapImage?> GetRuneIcon(int runeId, CancellationToken cancellation = default);
}
