using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace csm.Client.ViewModel;

public partial class MostPlayed : ObservableObject
{
    public int ChampionId { get; set; }

    public string ChampionName { get; set; } = string.Empty;

    public int GamesPlayed { get; set; }

    public int Wins { get; set; }

    public int Losses { get; set; }

    public double Winrate { get; set; }

    public double Kda { get; set; }

    [ObservableProperty]
    private BitmapImage? _icon;

    public string GamesDisplay => GamesPlayed == 1 ? "1 Game" : $"{GamesPlayed} Games";

    public string WinrateDisplay => $"{Winrate:F1}%";

    public string WinLossDisplay => $"{Wins}W {Losses}L";

    public string KdaDisplay => $"{Kda:F2}:1 KDA";

    public bool IsPositiveWinrate => Winrate >= 50.0;
}
