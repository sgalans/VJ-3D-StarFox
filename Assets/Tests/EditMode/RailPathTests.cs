using NUnit.Framework;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ.Tests
{
    public class RailPathTests
    {
        const float Eps = 1e-3f;

        static void AssertNear(Vector3 expected, Vector3 actual, float eps = Eps)
        {
            Assert.AreEqual(expected.x, actual.x, eps, "x");
            Assert.AreEqual(expected.y, actual.y, eps, "y");
            Assert.AreEqual(expected.z, actual.z, eps, "z");
        }

        [Test]
        public void Straight_MovesAlongPlusZ()
        {
            var p = new RailPath(Vector3.zero).Straight(100f);
            Assert.AreEqual(100f, p.Length, Eps);
            AssertNear(new Vector3(0f, 0f, 40f), p.Evaluate(40f).Position);
            Assert.AreEqual(0f, p.Evaluate(40f).Yaw, Eps);
        }

        [Test]
        public void RightTurn_EndsAtExpectedPointAndHeading()
        {
            var p = new RailPath(Vector3.zero).Straight(100f).Turn(90f, 50f);
            Assert.AreEqual(100f + Mathf.PI * 0.5f * 50f, p.Length, Eps);
            var end = p.Evaluate(p.Length - 1e-4f);
            AssertNear(new Vector3(50f, 0f, 150f), end.Position, 0.01f);
            Assert.AreEqual(90f, end.Yaw, 0.01f);
            AssertNear(new Vector3(1f, 0f, 0f), end.Forward, 0.001f);
        }

        [Test]
        public void LeftTurn_GoesTowardsMinusX()
        {
            var p = new RailPath(Vector3.zero).Turn(-90f, 20f);
            var end = p.Evaluate(p.Length);
            AssertNear(new Vector3(-20f, 0f, 20f), end.Position, 0.01f);
            Assert.AreEqual(-90f, end.Yaw, 0.01f);
        }

        [Test]
        public void PositionIsContinuous_AlongTheWholePath()
        {
            var p = LevelLayout.BuildPath();
            Vector3 prev = p.Evaluate(0f).Position;
            for (float d = 0.5f; d <= p.Length; d += 0.5f)
            {
                Vector3 cur = p.Evaluate(d).Position;
                Assert.LessOrEqual(Vector3.Distance(prev, cur), 0.5f + 1e-3f, "jump at distance " + d);
                prev = cur;
            }
        }

        [Test]
        public void ForwardMatchesDirectionOfTravel()
        {
            var p = new RailPath(Vector3.zero).Straight(10f).Turn(90f, 30f).Straight(10f);
            for (float d = 1f; d < p.Length - 1f; d += 3f)
            {
                Vector3 a = p.Evaluate(d).Position;
                Vector3 b = p.Evaluate(d + 0.01f).Position;
                Vector3 travel = (b - a).normalized;
                AssertNear(travel, p.Evaluate(d).Forward, 0.01f);
            }
        }

        [Test]
        public void PastTheEnd_ContinuesStraight_AndNegativeClampsToStart()
        {
            var p = new RailPath(Vector3.zero).Straight(10f).Turn(90f, 10f);
            var end = p.Evaluate(p.Length);
            var beyond = p.Evaluate(p.Length + 5f);
            AssertNear(end.Position + end.Forward * 5f, beyond.Position, 0.01f);
            AssertNear(Vector3.zero, p.Evaluate(-3f).Position);
        }

        [Test]
        public void InvalidSegments_Throw()
        {
            var p = new RailPath(Vector3.zero);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => p.Straight(0f));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => p.Turn(90f, 0f));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => p.Turn(0f, 10f));
        }
    }
}
