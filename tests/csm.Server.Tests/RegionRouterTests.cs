using csm.Server.Riot;

namespace csm.Server.Tests
{
    public class RegionRouterTests
    {
        [Theory]
        [InlineData("euw", "euw1", "europe")]
        [InlineData("EUW", "euw1", "europe")]
        [InlineData("euw1", "euw1", "europe")]
        [InlineData("na", "na1", "americas")]
        [InlineData("na1", "na1", "americas")]
        [InlineData("eune", "eun1", "europe")]
        [InlineData("eun1", "eun1", "europe")]
        [InlineData("kr", "kr", "asia")]
        [InlineData("KR", "kr", "asia")]
        public void Resolve_ValidAliases_ReturnsExpectedRoute(string alias, string expectedPlatform, string expectedRegional)
        {
            var route = RegionRouter.Resolve(alias);

            Assert.Equal(expectedPlatform, route.Platform);
            Assert.Equal(expectedRegional, route.Regional);
        }

        [Fact]
        public void Resolve_UnknownAlias_ThrowsException()
        {
            var exception = Assert.Throws<Exception>(() => RegionRouter.Resolve("invalid"));

            Assert.Contains("Unknown region alias", exception.Message);
        }
    }
}
