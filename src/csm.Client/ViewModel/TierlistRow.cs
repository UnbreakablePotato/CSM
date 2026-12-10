using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace csm.Client.ViewModel
{
    public class TierlistRow : ObservableObject
    {
        public int Rank { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public int Lane { get; set; }

        public double WinRate { get; set; }

        public double PickRate { get; set; }

        public int GamesPlayed { get; set; }

        private BitmapImage? _icon;
        public BitmapImage? Icon
        {
            get => _icon;
            set => SetProperty(ref _icon, value);
        }
    }
}
