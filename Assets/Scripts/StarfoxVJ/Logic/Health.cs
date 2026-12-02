using System;

namespace StarfoxVJ.Logic
{
    /// <summary>Hit points of enemies, the boss and destructible objects.</summary>
    public class Health
    {
        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public float Fraction => (float)Current / Max;

        public Health(int max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        /// <summary>Returns true only on the hit that kills.</summary>
        public bool Damage(int amount)
        {
            if (amount <= 0 || IsDead) return false;
            Current = Math.Max(0, Current - amount);
            return Current == 0;
        }
    }
}
