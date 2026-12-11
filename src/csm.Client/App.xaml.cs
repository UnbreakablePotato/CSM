using System.Net.Http;
using System.Windows;
using csm.Client.Services;
using csm.Client.ViewModel;
using DotNetEnv;

namespace csm.Client;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private HttpClient? _httpClient;
    private DataDragonService? _championIconService;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Env.TraversePath().Load();
        var apiBaseUrl = Environment.GetEnvironmentVariable("CSM_API_BASE_URL");
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
            apiBaseUrl = "http://localhost:5021/";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(apiBaseUrl.EndsWith('/') ? apiBaseUrl : $"{apiBaseUrl}/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
        ICSMApiService apiService = new CSMApiService(_httpClient);
        _championIconService = new DataDragonService();
        IDataDragonService championIconService = _championIconService;
        ILCUApiService lcuService = new LCUApiService();
        ClientCache cache = new ClientCache(new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions()));

        INavigationService navigationService = null!;
        navigationService = new NavigationService(viewModelType => viewModelType switch
        {
            Type t when t == typeof(HomeViewModel) => new HomeViewModel(navigationService),
            Type t when t == typeof(TierlistViewModel) => new TierlistViewModel(navigationService, apiService, championIconService, lcuService, cache),
            Type t when t == typeof(LeaderboardViewModel) => new LeaderboardViewModel(navigationService, apiService, championIconService, cache),
            Type t when t == typeof(BuildViewModel) => new BuildViewModel(null, navigationService, apiService, championIconService, lcuService, cache),
            Type t when t == typeof(ProfileViewModel) => new ProfileViewModel(navigationService, apiService, championIconService),
            _ => throw new InvalidOperationException($"No ViewModel factory registered for {viewModelType.Name}.")
        });

        var mainViewModel = new MainViewModel(navigationService);
        navigationService.NavigateTo<HomeViewModel>();

        var mainWindow = new MainWindow
        {
            DataContext = mainViewModel
        };
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _httpClient?.Dispose();
        _championIconService?.Dispose();
        base.OnExit(e);
    }
}
