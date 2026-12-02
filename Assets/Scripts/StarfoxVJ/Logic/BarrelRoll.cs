using System;

namespace StarfoxVJ.Logic
{
    /// <summary>
    /// Timing of the barrel roll: a short spin with a brief invulnerability window and a cooldown.
    /// </summary>
    public class BarrelRoll
    {
        public float Duration { get; }
        public float InvulnerableTime { get; }
        public float Cooldown { get; }

        float elapsed = -1f;
        float cooldownLeft;

        /// <summary>+1 = roll to the right, -1 = roll to the left.</summary>
        public int Direction { get; private set; } = 1;

        public bool IsRolling => elapsed >= 0f && elapsed < Duration;
        public bool IsInvulnerable => elapsed >= 0f && elapsed < InvulnerableTime;
        public bool IsReady => !IsRolling && cooldownLeft <= 0f;

        /// <summary>0..1 while rolling, 0 otherwise.</summary>
        public float Progress => IsRolling ? elapsed / Duration : 0f;

        public BarrelRoll(float duration = 0.6f, float invulnerableTime = 0.45f, float cooldown = 0.9f)
        {
            if (duration <= 0f) throw new ArgumentOutOfRangeException(nameof(duration));
            Duration = duration;
            InvulnerableTime = Math.Min(invulnerableTime, duration);
            Cooldown = Math.Max(cooldown, duration);
        }

        public bool TryStart(int direction)
        {
            if (!IsReady) return false;
            elapsed = 0f;
            cooldownLeft = Cooldown;
            Direction = direction < 0 ? -1 : 1;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            if (cooldownLeft > 0f) cooldownLeft = Math.Max(0f, cooldownLeft - deltaTime);
            if (elapsed >= 0f)
            {
                elapsed += deltaTime;
                if (elapsed >= Duration) elapsed = -1f;
            }
        }

        public void Cancel()
        {
            elapsed = -1f;
            cooldownLeft = 0f;
        }
    }
}
