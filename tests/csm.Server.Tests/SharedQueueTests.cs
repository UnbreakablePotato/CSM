using csm.Server.Pipeline;

namespace csm.Server.Tests
{
    public class SharedQueueTests
    {
        [Fact]
        public void ResetForNewCycle_ClearsVisitedDictionariesAndUpdatesStartTime()
        {
            var queue = new SharedQueue();
            long initialStartTime = queue.CycleStartTimeUnixSeconds;

            queue.VisitedPuuids.TryAdd("puuid-1", true);
            queue.VisitedPuuids.TryAdd("puuid-2", true);
            queue.VisitedMatches.TryAdd("EUW1_12345", true);

            queue.ResetForNewCycle();

            Assert.Empty(queue.VisitedPuuids);
            Assert.Empty(queue.VisitedMatches);

            long expectedWindowStart = DateTimeOffset.UtcNow.AddHours(-24).ToUnixTimeSeconds();
            Assert.True(queue.CycleStartTimeUnixSeconds >= initialStartTime);
            Assert.InRange(queue.CycleStartTimeUnixSeconds, expectedWindowStart - 5, expectedWindowStart + 5);
        }
    }
}
