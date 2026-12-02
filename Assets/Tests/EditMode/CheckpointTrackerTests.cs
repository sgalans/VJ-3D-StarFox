using NUnit.Framework;
using StarfoxVJ.Logic;

namespace StarfoxVJ.Tests
{
    public class CheckpointTrackerTests
    {
        [Test]
        public void StartsWithNoCheckpoint_AndRespawnsAtStart()
        {
            var c = new CheckpointTracker(100f, 200f);
            Assert.AreEqual(-1, c.LastReached);
            Assert.AreEqual(0f, c.RespawnDistance);
        }

        [Test]
        public void Update_ReportsEachCheckpointOnceInOrder()
        {
            var c = new CheckpointTracker(200f, 100f); // unsorted on purpose
            Assert.AreEqual(-1, c.Update(50f));
            Assert.AreEqual(0, c.Update(100f));
            Assert.AreEqual(-1, c.Update(150f));
            Assert.AreEqual(100f, c.RespawnDistance);
            Assert.AreEqual(1, c.Update(250f));
            Assert.AreEqual(-1, c.Update(300f));
            Assert.AreEqual(200f, c.RespawnDistance);
        }

        [Test]
        public void Update_SkippingPastSeveralCheckpoints_ReturnsTheLast()
        {
            var c = new CheckpointTracker(100f, 200f);
            Assert.AreEqual(1, c.Update(1000f));
            Assert.AreEqual(1, c.LastReached);
        }

        [Test]
        public void SetReached_IsClamped_AndResetClears()
        {
            var c = new CheckpointTracker(100f, 200f);
            c.SetReached(10);
            Assert.AreEqual(1, c.LastReached);
            c.SetReached(-7);
            Assert.AreEqual(-1, c.LastReached);
            c.SetReached(0);
            Assert.AreEqual(100f, c.RespawnDistance);
            c.Reset();
            Assert.AreEqual(0f, c.RespawnDistance);
        }
    }
}
