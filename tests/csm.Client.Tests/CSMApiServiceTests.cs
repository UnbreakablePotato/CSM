using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using csm.Client.DTO;
using csm.Client.Services;

namespace csm.Client.Tests
{
    public class CSMApiServiceTests
    {
        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

            public Uri? LastRequestUri { get; private set; }

            public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            {
                _responder = responder;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequestUri = request.RequestUri;
                return Task.FromResult(_responder(request));
            }
        }

        private static CSMApiService CreateService(StubHttpMessageHandler handler)
        {
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://localhost:7000/")
            };
            return new CSMApiService(httpClient);
        }

        [Fact]
        public async Task GetTierlistAsync_WhenNotFound_ReturnsNull()
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
            var service = CreateService(handler);

            var result = await service.GetTierlistAsync(TestContext.Current.CancellationToken);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetTierlistAsync_WhenOk()
        {
            var expectedTierlist = new Tierlist
            {
                TierlistCollection = new List<TierListRow>
                {
                    new TierListRow
                    {
                        ChampionName = "Ahri",
                        Position = "MID",
                        Winrate = 52.5
                    }
                }
            };
            string json = JsonSerializer.Serialize(expectedTierlist);
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            var service = CreateService(handler);
            var result = await service.GetTierlistAsync(TestContext.Current.CancellationToken);
            Assert.NotNull(result);
            Assert.Equal("Ahri", result.TierlistCollection[0].ChampionName);
            Assert.Equal("MID", result.TierlistCollection[0].Position);
            Assert.Equal(52.5, result.TierlistCollection[0].Winrate);
        }

        [Fact]
        public async Task GetSummonerProfileAsync_WhenNotFound_ReturnsNull()
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
            var service = CreateService(handler);

            var result = await service.GetSummonerProfileAsync("euw", "NoSuchPlayer", "EUW", TestContext.Current.CancellationToken);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetSummonerProfileAsync_WhenOk()
        {
            var expectedProfile = new SummonerProfileDto
            {
                GameName = "TestPlayer",
                TagLine = "EUW",
                SummonerLevel = 30,
            };
            string json = JsonSerializer.Serialize(expectedProfile);
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            var service = CreateService(handler);
            var result = await service.GetSummonerProfileAsync("euw", "TestPlayer", "EUW", TestContext.Current.CancellationToken);
            Assert.NotNull(result);
            Assert.Equal("TestPlayer", result.GameName);
            Assert.Equal(30, result.SummonerLevel);
        }

        [Fact]
        public async Task GetBuildAsync_UrlEncodesChampionNameAndDeserializesResponse()
        {
            var expectedBuild = new Build
            {
                ChampionName = "Lee Sin",
                Position = "JUNGLE",
                Winrate = 51.25,
                Pickrate = 12.5,
                GamesPlayed = 420
            };

            string json = JsonSerializer.Serialize(expectedBuild);
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            var service = CreateService(handler);

            var result = await service.GetBuildAsync("Lee Sin", "JUNGLE", TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Equal("Lee Sin", result.ChampionName);
            Assert.Equal(51.25, result.Winrate);
            Assert.Equal("https://localhost:7000/api/v1/champions/Lee%20Sin/JUNGLE", handler.LastRequestUri?.AbsoluteUri);
        }

        [Fact]
        public async Task GetTierlistAsync_WhenServerReturnsError_ThrowsHttpRequestException()
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var service = CreateService(handler);

            await Assert.ThrowsAsync<HttpRequestException>(() =>
                service.GetTierlistAsync(TestContext.Current.CancellationToken));
        }
    }
}
