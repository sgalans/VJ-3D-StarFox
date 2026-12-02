using NUnit.Framework;
using StarfoxVJ.Logic;

namespace StarfoxVJ.Tests
{
    public class ShipStatsTests
    {
        [Test]
        public void NewShip_HasFullShieldDefaultLivesAndBombs()
        {
            var s = new ShipStats();
            Assert.AreEqual(ShipStats.DefaultMaxShield, s.Shield);
            Assert.AreEqual(ShipStats.DefaultLives, s.Lives);
            Assert.AreEqual(ShipStats.DefaultBombs, s.Bombs);
            Assert.AreEqual(0, s.LaserLevel);
            Assert.IsFalse(s.IsDestroyed);
            Assert.AreEqual(1f, s.ShieldFraction, 1e-6f);
        }

        [Test]
        public void TakeDamage_ReducesShield_AndReportsDestructionOnlyOnce()
        {
            var s = new ShipStats(maxShield: 30);
            Assert.IsFalse(s.TakeDamage(10));
            Assert.AreEqual(20, s.Shield);
            Assert.IsTrue(s.TakeDamage(50));
            Assert.AreEqual(0, s.Shield);
            Assert.IsTrue(s.IsDestroyed);
            Assert.IsFalse(s.TakeDamage(10), "an already destroyed ship cannot be destroyed again");
        }

        [Test]
        public void TakeDamage_IgnoresZeroAndNegative()
        {
            var s = new ShipStats();
            Assert.IsFalse(s.TakeDamage(0));
            Assert.IsFalse(s.TakeDamage(-5));
            Assert.AreEqual(s.MaxShield, s.Shield);
        }

        [Test]
        public void RestoreShield_IsCappedAtMax_AndDoesNotReviveDestroyedShip()
        {
            var s = new ShipStats(maxShield: 100);
            s.TakeDamage(60);
            s.RestoreShield(30);
            Assert.AreEqual(70, s.Shield);
            s.RestoreShield(500);
            Assert.AreEqual(100, s.Shield);

            s.TakeDamage(100);
            s.RestoreShield(50);
            Assert.AreEqual(0, s.Shield);
        }

        [Test]
        public void LaserUpgrades_StopAtMax_AndAreLostOnRespawn()
        {
            var s = new ShipStats();
            Assert.IsTrue(s.UpgradeLaser());
            Assert.IsTrue(s.UpgradeLaser());
            Assert.IsFalse(s.UpgradeLaser());
            Assert.AreEqual(ShipStats.MaxLaserLevel, s.LaserLevel);

            s.TakeDamage(s.MaxShield);
            s.LoseLife();
            s.Respawn();
            Assert.AreEqual(0, s.LaserLevel);
            Assert.AreEqual(s.MaxShield, s.Shield);
        }

        [Test]
        public void Bombs_CanBeUsedUntilEmpty_AndAreCapped()
        {
            var s = new ShipStats(bombs: 2);
            Assert.IsTrue(s.TryUseBomb());
            Assert.IsTrue(s.TryUseBomb());
            Assert.IsFalse(s.TryUseBomb());
            s.AddBombs(100);
            Assert.AreEqual(ShipStats.MaxBombs, s.Bombs);
        }

        [Test]
        public void Respawn_GivesAtLeastDefaultBombs()
        {
            var s = new ShipStats(bombs: 0);
            s.Respawn();
            Assert.AreEqual(ShipStats.DefaultBombs, s.Bombs);
            s.AddBombs(4);
            s.Respawn();
            Assert.AreEqual(ShipStats.DefaultBombs + 4, s.Bombs);
        }

        [Test]
        public void LosingAllLives_IsGameOver()
        {
            var s = new ShipStats(lives: 2);
            s.LoseLife();
            Assert.IsFalse(s.IsGameOver);
            s.LoseLife();
            Assert.IsTrue(s.IsGameOver);
            s.LoseLife();
            Assert.AreEqual(0, s.Lives, "lives never go negative");
        }
    }
}
