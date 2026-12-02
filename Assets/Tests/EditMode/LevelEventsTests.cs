using System.Linq;
using NUnit.Framework;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ.Tests
{
    public class LevelEventsTests
    {
        RailPath path;
        CheckpointTracker checkpoints;
        System.Collections.Generic.List<LevelEvent> events;

        [SetUp]
        public void SetUp()
        {
            path = LevelLayout.BuildPath();
            checkpoints = LevelLayout.BuildCheckpoints(path);
            events = LevelEvents.Build(path, checkpoints);
        }

        [Test]
        public void Level_LastsAboutFiveMinutes()
        {
            float seconds = LevelLayout.FlightSeconds(path);
            Assert.That(seconds, Is.InRange(240f, 330f), "flight time " + seconds + " s");
        }

        [Test]
        public void Events_AreSorted_AndInsideTheLevelBeforeTheBoss()
        {
            for (int i = 1; i < events.Count; i++)
                Assert.LessOrEqual(events[i - 1].Distance, events[i].Distance);
            Assert.Greater(events.First().Distance, 100f);
            Assert.Less(events.Last().Distance, path.Length - LevelLayout.BossApproach);
        }

        [Test]
        public void Level_HasThreeEnemyTypes_AndBothKindsOfMovingObstacle()
        {
            var kinds = events.Select(e => e.Kind).ToList();
            Assert.Contains(EventKind.Turret, kinds);
            Assert.Contains(EventKind.Squadron, kinds);
            Assert.Contains(EventKind.Chaser, kinds);
            Assert.Contains(EventKind.SlidingWall, kinds);
            Assert.Contains(EventKind.SpinningBar, kinds);
            Assert.Contains(EventKind.Tower, kinds);
            Assert.Contains(EventKind.Block, kinds);
        }

        [Test]
        public void EnemiesDrop_AllThreePickups()
        {
            var drops = events.Where(e => e.Kind != EventKind.SupplyRing).Select(e => e.Drop).ToList();
            Assert.Contains(PickupKind.SupplyRing, drops);
            Assert.Contains(PickupKind.LaserUpgrade, drops);
            Assert.Contains(PickupKind.Bomb, drops);
        }

        [Test]
        public void EachCheckpoint_IsFollowedByALaserUpgrade()
        {
            for (int i = 0; i < checkpoints.Count; i++)
            {
                float cp = checkpoints.GetDistance(i);
                bool found = events.Any(e => e.Drop == PickupKind.LaserUpgrade && e.Distance > cp && e.Distance < cp + 500f);
                Assert.IsTrue(found, "no laser upgrade after checkpoint " + (i + 1));
            }
        }

        [Test]
        public void NoHazard_NearACheckpoint()
        {
            foreach (var e in events.Where(e => e.IsHazard))
                Assert.IsFalse(LevelEvents.NearCheckpoint(checkpoints, e.Distance), e.ToString());
        }

        [Test]
        public void HazardsLeaveRoomToPass()
        {
            // Static towers and blocks stay inside +-7 m, so there is always a gap in a 18 m wide lane.
            foreach (var e in events.Where(e => e.Kind == EventKind.Tower || e.Kind == EventKind.Block))
                Assert.LessOrEqual(Mathf.Abs(e.Lateral), 7f, e.ToString());
        }

        [Test]
        public void Build_IsDeterministic()
        {
            var again = LevelEvents.Build(path, checkpoints);
            Assert.AreEqual(events.Count, again.Count);
            for (int i = 0; i < events.Count; i++)
            {
                Assert.AreEqual(events[i].Kind, again[i].Kind);
                Assert.AreEqual(events[i].Distance, again[i].Distance);
            }
        }

        [Test]
        public void FirstDynamicIndex_SkipsEventsBehindTheRestartPoint()
        {
            Assert.AreEqual(0, LevelEvents.FirstDynamicIndex(events, 0f, 0f));
            float restart = checkpoints.GetDistance(0);
            int idx = LevelEvents.FirstDynamicIndex(events, restart, 0f);
            Assert.Greater(idx, 0);
            Assert.GreaterOrEqual(events[idx].Distance, restart);
            Assert.Less(events[idx - 1].Distance, restart);
            Assert.AreEqual(events.Count, LevelEvents.FirstDynamicIndex(events, path.Length, 0f));
        }

        [Test]
        public void ClampToLane_KeepsPickupsReachable()
        {
            var v = LevelLayout.ClampToLane(30f, -20f);
            Assert.AreEqual(LevelLayout.LaneHalfWidth, v.x, 1e-5f);
            Assert.AreEqual(LevelLayout.LaneMinY, v.y, 1e-5f);
            v = LevelLayout.ClampToLane(-2f, 1f);
            Assert.AreEqual(-2f, v.x, 1e-5f);
            Assert.AreEqual(1f, v.y, 1e-5f);
        }

        [Test]
        public void PointOnRail_AddsSideAndHeightOffsets()
        {
            var p = new RailPath(Vector3.zero).Straight(100f);
            var point = LevelLayout.PointOnRail(p, 50f, 3f, 2f);
            Assert.AreEqual(3f, point.x, 1e-4f);
            Assert.AreEqual(LevelLayout.AnchorHeight + 2f, point.y, 1e-4f);
            Assert.AreEqual(50f, point.z, 1e-4f);
        }
    }
}
