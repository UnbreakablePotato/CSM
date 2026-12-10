using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using csm.Client.Services;

namespace csm.Client.ViewModel;

public partial class HomeViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public IReadOnlyList<string> Regions { get; } = ["EUW", "EUNE", "NA", "KR"];

    [ObservableProperty]
    private string _selectedRegion = "EUW";

    [ObservableProperty]
    private string _gameName = string.Empty;

    [ObservableProperty]
    private string _tag = string.Empty;

    public HomeViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void Search()
    {
        string gameName = GameName.Trim();
        string tag = Tag.Trim().TrimStart('#').Trim();
        if (string.IsNullOrWhiteSpace(gameName) || string.IsNullOrWhiteSpace(tag))
            return;

        var profile = _navigationService.NavigateTo<ProfileViewModel>();
        profile.Region = SelectedRegion;
        profile.GameName = gameName;
        profile.Tag = tag;
        _ = profile.LoadProfileAsync();
    }
}
