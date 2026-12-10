using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace csm.Client.ViewModel;

public partial class MatchHistoryRow : ObservableObject
{
    public string MatchId { get; set; } = string.Empty;

    public int ChampionId { get; set; }

    public string ChampionName { get; set; } = string.Empty;

    public string Position { get; set; } = string.Empty;

    public int Kills { get; set; }

    public int Deaths { get; set; }

    public int Assists { get; set; }

    public double Kda { get; set; }

    public bool Win { get; set; }

    public int Cs { get; set; }

    public int SummonerSpell1Id { get; set; }

    public int SummonerSpell2Id { get; set; }

    public int[] Items { get; set; } = new int[7];

    [ObservableProperty]
    private BitmapImage? _championIcon;

    [ObservableProperty]
    private BitmapImage? _spell1Icon;

    [ObservableProperty]
    private BitmapImage? _spell2Icon;

    [ObservableProperty]
    private BitmapImage? _item0Icon;

    [ObservableProperty]
    private BitmapImage? _item1Icon;

    [ObservableProperty]
    private BitmapImage? _item2Icon;

    [ObservableProperty]
    private BitmapImage? _item3Icon;

    [ObservableProperty]
    private BitmapImage? _item4Icon;

    [ObservableProperty]
    private BitmapImage? _item5Icon;

    [ObservableProperty]
    private BitmapImage? _trinketIcon;

    public string OutcomeText => Win ? "Victory" : "Defeat";

    public string PositionDisplay => FormatPosition(Position);

    public bool HasPosition => !string.IsNullOrEmpty(PositionDisplay);

    public string KdaDisplay => Deaths == 0 ? "Perfect KDA" : $"{Kda:F2}:1 KDA";

    public string CsDisplay => $"{Cs} CS";

    public bool HasSpells => SummonerSpell1Id > 0 || SummonerSpell2Id > 0;

    private static string FormatPosition(string? position)
    {
        if (string.IsNullOrWhiteSpace(position))
            return string.Empty;

        return position.Trim().ToUpperInvariant() switch
        {
            "TOP" => "Top",
            "JUNGLE" => "Jungle",
            "MIDDLE" or "MID" => "Mid",
            "BOTTOM" or "BOT" => "Bot",
            "UTILITY" or "SUPPORT" => "Support",
            "INVALID" => string.Empty,
            string other => char.ToUpperInvariant(other[0]) + other[1..].ToLowerInvariant()
        };
    }
}
