using csm.Client.DTO;
using csm.Client.Services;
using csm.Client.ViewModel;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace csm.Client.Tests
{
    public class TierlistViewModelTests
    {
        [Fact]
        public async Task LoadTierlistAsync_PopulatesChampionsAndUsesCacheOnSecondCall()
        {
            var navigationMock = new Mock<INavigationService>();
            var apiMock = new Mock<ICSMApiService>();
            var dataDragonMock = new Mock<IDataDragonService>();
            var lcuMock = new Mock<ILCUApiService>();

            var tierlistResponse = new Tierlist
            {
                TierlistCollection = new List<TierListRow>
                {
                    new TierListRow { Rank = 2, ChampionName = "Jinx", Position = "BOTTOM", Winrate = 51.0, Pickrate = 18.0, TotalGames = 500 },
                    new TierListRow { Rank = 1, ChampionName = "Ahri", Position = "MIDDLE", Winrate = 52.5, Pickrate = 14.0, TotalGames = 600 }
                }
            };

            apiMock
                .Setup(x => x.GetTierlistAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(tierlistResponse);

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var clientCache = new ClientCache(memoryCache);

            var viewModel = new TierlistViewModel(
                navigationMock.Object,
                apiMock.Object,
                dataDragonMock.Object,
                lcuMock.Object,
                clientCache);

            // First load: fetches from API and caches result
            await viewModel.LoadTierlistAsync(TestContext.Current.CancellationToken);

            Assert.Equal(2, viewModel.Champions.Count);
            Assert.Equal("Ahri", viewModel.Champions[0].Name);
            Assert.Equal(0.525, viewModel.Champions[0].WinRate, precision: 4);
            Assert.Equal("Jinx", viewModel.Champions[1].Name);
            Assert.False(viewModel.IsLoading);
            Assert.False(viewModel.HasError);

            // Second load: served from ClientCache without calling the API again
            await viewModel.LoadTierlistAsync(TestContext.Current.CancellationToken);

            Assert.Equal(2, viewModel.Champions.Count);
            apiMock.Verify(x => x.GetTierlistAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
