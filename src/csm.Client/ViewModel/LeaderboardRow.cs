using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using csm.Client.DTO;

namespace csm.Client.ViewModel
{
    public class LeaderboardRow : ObservableObject
    {
        public int Rank { get; set; }

        public string Server { get; set; } = "EUW";

        public string GameName { get; set; } = string.Empty;
        public string TagLine { get; set; } = string.Empty;
        public string SummonerName => string.IsNullOrEmpty(TagLine) ? GameName ?? string.Empty : $"{GameName}#{TagLine}";
        public int LeaguePoints { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate => Wins + Losses == 0 ? 0 : (double)Wins / (Wins + Losses);

        public int GamesPlayed => Wins + Losses;
        public int ProfileIconId { get; set; }
        public required Entry Entry { get; init; }

        private BitmapImage? _icon;
        public BitmapImage? Icon
        {
            get => _icon;
            set => SetProperty(ref _icon, value);
        }
    }
}