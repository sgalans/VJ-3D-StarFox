using NUnit.Framework;
using StarfoxVJ.Logic;

namespace StarfoxVJ.Tests
{
    public class LevelLayoutTests
    {
        [Test]
        public void Level_HasACurve_TwoCheckpointsInOrder_AndBossAtTheEnd()
        {
            var path = LevelLayout.BuildPath();
            var cps = LevelLayout.BuildCheckpoints(path);

            Assert.AreEqual(2, cps.Count);
            Assert.Greater(cps.GetDistance(0), 0f);
            Assert.Greater(cps.GetDistance(1), cps.GetDistance(0));
            Assert.Less(cps.GetDistance(1), path.Length - LevelLayout.BossApproach);

            // The rail turns at least once (the teacher asked for curves).
            bool turns = false;
            for (float d = 0f; d < path.Length; d += 50f)
                if (System.Math.Abs(path.Evaluate(d).Yaw) > 45f) turns = true;
            Assert.IsTrue(turns, "the rail never turns");
        }

        [Test]
        public void JumpKeys_GoToStartCheckpointsAndBoss_InIncreasingOrder()
        {
            var path = LevelLayout.BuildPath();
            var cps = LevelLayout.BuildCheckpoints(path);
            float prev = -1f;
            for (int key = 0; key <= 3; key++)
            {
                float d = LevelLayout.JumpDistance(key, path, cps);
                Assert.Greater(d, prev, "key " + key);
                Assert.LessOrEqual(d, path.Length);
                prev = d;
            }
            Assert.AreEqual(0f, LevelLayout.JumpDistance(0, path, cps));
            Assert.AreEqual(cps.GetDistance(0), LevelLayout.JumpDistance(1, path, cps));
            Assert.AreEqual(cps.GetDistance(1), LevelLayout.JumpDistance(2, path, cps));
        }
    }
}
