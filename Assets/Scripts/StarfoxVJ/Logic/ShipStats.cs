using System;

namespace StarfoxVJ.Logic
{
    /// <summary>
    /// Shield, lives, bombs and laser level of the player's ship.
    /// Plain C# (no MonoBehaviour) so it can be unit tested.
    /// </summary>
    public class ShipStats
    {
        public const int DefaultMaxShield = 100;
        public const int DefaultLives = 3;
        public const int DefaultBombs = 3;
        public const int MaxBombs = 9;
        public const int MaxLaserLevel = 2;

        public int MaxShield { get; }
        public int Shield { get; private set; }
        public int Lives { get; private set; }
        public int Bombs { get; private set; }

        /// <summary>0 = single laser, 1 = twin laser, 2 = hyper (twin, stronger) laser.</summary>
        public int LaserLevel { get; private set; }

        public bool IsDestroyed => Shield <= 0;
        public bool IsGameOver => Lives <= 0;
        public float ShieldFraction => MaxShield <= 0 ? 0f : (float)Shield / MaxShield;

        public ShipStats(int maxShield = DefaultMaxShield, int lives = DefaultLives, int bombs = DefaultBombs)
        {
            if (maxShield <= 0) throw new ArgumentOutOfRangeException(nameof(maxShield));
            MaxShield = maxShield;
            Shield = maxShield;
            Lives = Math.Max(0, lives);
            Bombs = Math.Min(MaxBombs, Math.Max(0, bombs));
        }

        /// <summary>Applies damage. Returns true only when this hit destroys the ship.</summary>
        public bool TakeDamage(int amount)
        {
            if (amount <= 0 || IsDestroyed) return false;
            Shield = Math.Max(0, Shield - amount);
            return Shield == 0;
        }

        /// <summary>Restores shield (e.g. Supply Ring). Does nothing to a destroyed ship.</summary>
        public void RestoreShield(int amount)
        {
            if (amount <= 0 || IsDestroyed) return;
            Shield = Math.Min(MaxShield, Shield + amount);
        }

        /// <summary>Returns false when the laser is already at max level.</summary>
        public bool UpgradeLaser()
        {
            if (LaserLevel >= MaxLaserLevel) return false;
            LaserLevel++;
            return true;
        }

        public bool TryUseBomb()
        {
            if (Bombs <= 0) return false;
            Bombs--;
            return true;
        }

        public void AddBombs(int amount)
        {
            if (amount <= 0) return;
            Bombs = Math.Min(MaxBombs, Bombs + amount);
        }

        public void AddLife() => Lives++;

        /// <summary>Called once when the ship is destroyed.</summary>
        public void LoseLife()
        {
            if (Lives > 0) Lives--;
        }

        /// <summary>New ship after a death: full shield, laser upgrades lost, at least the default bombs.</summary>
        public void Respawn()
        {
            Shield = MaxShield;
            LaserLevel = 0;
            Bombs = Math.Max(Bombs, DefaultBombs);
        }
    }
}
