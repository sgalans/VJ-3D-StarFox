using System;
using System.Collections.Generic;

namespace StarfoxVJ.Logic
{
    public enum EventKind
    {
        // Static, built with the level
        Turret,
        TurretPair,
        Tower,          // tall pillar: fly around it
        Block,          // low wide block: fly over it
        SlidingWall,    // obstacle that slides across the lane
        SpinningBar,    // obstacle that rotates around the rail
        SupplyRing,     // pickup floating in the lane
        // Dynamic, spawned while flying
        Squadron,       // fighters in V formation flying at the player
        Chaser          // ship that overtakes the player and strafes in front of it
    }

    public enum PickupKind { None, SupplyRing, LaserUpgrade, Bomb }

    /// <summary>One thing that happens at a distance along the rail.</summary>
    public struct LevelEvent
    {
        public float Distance;
        public EventKind Kind;
        /// <summary>Sideways position in metres (negative = left).</summary>
        public float Lateral;
        /// <summary>What the enemy (or its leader) drops when destroyed.</summary>
        public PickupKind Drop;

        public bool IsDynamic => Kind == EventKind.Squadron || Kind == EventKind.Chaser;
        public bool IsHazard => Kind == EventKind.Tower || Kind == EventKind.Block || Kind == EventKind.SlidingWall || Kind == EventKind.SpinningBar;

        public override string ToString() => $"{Kind} @ {Distance:0} m (x {Lateral:0.0}, drop {Drop})";
    }

    /// <summary>
    /// The level script: a repeating "beat" of encounters, with chasers placed at fixed points and
    /// a laser upgrade after each checkpoint (upgrades are lost on death). Built from a fixed seed,
    /// so the level is the same every time.
    /// </summary>
    public static class LevelEvents
    {
        public const float FirstEvent = 220f;
        public const float Spacing = 85f;
        public const float CheckpointClearance = 60f;

        static readonly EventKind[] Beat =
        {
            EventKind.Turret, EventKind.Tower, EventKind.Squadron, EventKind.Block,
            EventKind.Turret, EventKind.SupplyRing, EventKind.SlidingWall, EventKind.Squadron,
            EventKind.Tower, EventKind.TurretPair, EventKind.SpinningBar, EventKind.Block
        };

        static readonly PickupKind[] SquadronDrops = { PickupKind.SupplyRing, PickupKind.Bomb, PickupKind.SupplyRing, PickupKind.None };

        public static List<LevelEvent> Build(RailPath path, CheckpointTracker checkpoints, int seed = 2026)
        {
            var rng = new Random(seed);
            float R(float min, float max) => min + (float)rng.NextDouble() * (max - min);

            var events = new List<LevelEvent>();
            float last = path.Length - LevelLayout.BossApproach - 40f;

            // Chasers at fixed points: early, just after checkpoint 1, just after checkpoint 2.
            var chaserAt = new List<float> { path.Length * 0.18f };
            for (int i = 0; i < checkpoints.Count; i++) chaserAt.Add(checkpoints.GetDistance(i) + 250f);

            int beat = 0, squadron = 0;
            for (float d = FirstEvent; d < last; d += Spacing, beat++)
            {
                var kind = Beat[beat % Beat.Length];
                float lateral = R(-7f, 7f);
                float jitter = R(-15f, 15f);

                int chaser = chaserAt.FindIndex(c => Math.Abs(c - d) < Spacing * 0.5f);
                if (chaser >= 0)
                {
                    chaserAt.RemoveAt(chaser);
                    events.Add(new LevelEvent { Distance = d, Kind = EventKind.Chaser, Lateral = 0f, Drop = PickupKind.LaserUpgrade });
                    continue;
                }

                var e = new LevelEvent { Distance = d + jitter, Kind = kind, Lateral = lateral, Drop = PickupKind.None };
                if (kind == EventKind.Squadron) e.Drop = SquadronDrops[squadron++ % SquadronDrops.Length];
                if (kind == EventKind.TurretPair) e.Drop = PickupKind.Bomb;
                if (kind == EventKind.SlidingWall || kind == EventKind.SpinningBar || kind == EventKind.Squadron) e.Lateral = 0f;

                if (e.IsHazard && NearCheckpoint(checkpoints, e.Distance)) continue;
                events.Add(e);
            }

            events.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            return events;
        }

        public static bool NearCheckpoint(CheckpointTracker checkpoints, float d)
        {
            for (int i = 0; i < checkpoints.Count; i++)
                if (Math.Abs(checkpoints.GetDistance(i) - d) < CheckpointClearance) return true;
            return false;
        }

        /// <summary>
        /// Index of the first dynamic event still to spawn when (re)starting at <paramref name="startDistance"/>.
        /// Dynamic events start <paramref name="lead"/> metres before their distance.
        /// </summary>
        public static int FirstDynamicIndex(List<LevelEvent> events, float startDistance, float lead)
        {
            for (int i = 0; i < events.Count; i++)
                if (events[i].Distance - lead >= startDistance) return i;
            return events.Count;
        }
    }
}
