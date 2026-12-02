using NUnit.Framework;
using StarfoxVJ.Logic;

namespace StarfoxVJ.Tests
{
    public class BarrelRollTests
    {
        [Test]
        public void Roll_IsInvulnerableBriefly_ThenEnds()
        {
            var r = new BarrelRoll(duration: 0.6f, invulnerableTime: 0.4f, cooldown: 1f);
            Assert.IsTrue(r.TryStart(-1));
            Assert.AreEqual(-1, r.Direction);
            Assert.IsTrue(r.IsRolling);
            Assert.IsTrue(r.IsInvulnerable);

            r.Tick(0.45f);
            Assert.IsTrue(r.IsRolling);
            Assert.IsFalse(r.IsInvulnerable, "invulnerability is shorter than the roll");

            r.Tick(0.2f);
            Assert.IsFalse(r.IsRolling);
            Assert.AreEqual(0f, r.Progress);
        }

        [Test]
        public void Roll_CannotRestartDuringCooldown()
        {
            var r = new BarrelRoll(0.5f, 0.3f, 1f);
            Assert.IsTrue(r.TryStart(1));
            Assert.IsFalse(r.TryStart(1));
            r.Tick(0.7f);
            Assert.IsFalse(r.IsRolling);
            Assert.IsFalse(r.TryStart(1), "still cooling down");
            r.Tick(0.4f);
            Assert.IsTrue(r.TryStart(1));
        }

        [Test]
        public void Progress_GoesFromZeroToOne()
        {
            var r = new BarrelRoll(1f, 0.5f, 1f);
            r.TryStart(1);
            r.Tick(0.25f);
            Assert.AreEqual(0.25f, r.Progress, 1e-4f);
        }

        [Test]
        public void Cancel_ResetsEverything()
        {
            var r = new BarrelRoll();
            r.TryStart(1);
            r.Cancel();
            Assert.IsFalse(r.IsRolling);
            Assert.IsTrue(r.IsReady);
        }
    }

    public class HealthTests
    {
        [Test]
        public void Damage_KillsExactlyOnce()
        {
            var h = new Health(3);
            Assert.IsFalse(h.Damage(1));
            Assert.AreEqual(2f / 3f, h.Fraction, 1e-5f);
            Assert.IsTrue(h.Damage(5));
            Assert.IsTrue(h.IsDead);
            Assert.IsFalse(h.Damage(1));
            Assert.AreEqual(0, h.Current);
        }

        [Test]
        public void InvalidMax_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Health(0));
        }
    }
}
