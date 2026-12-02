using System;

namespace StarfoxVJ.Logic
{
    /// <summary>
    /// Numbers that describe the level: rail shape, speed, checkpoints and the boss arena.
    /// Kept in one place so the debug keys, the respawn logic and the tests agree.
    /// </summary>
    public static class LevelLayout
    {
        public const float RailSpeed = 28f;          // metres per second
        public const float AnchorHeight = 7f;        // rail height above the ground
        public const float BossApproach = 160f;      // the "3" key starts this far before the rail end
        public const float BossArenaAhead = 55f;     // boss distance past the rail end

        public static RailPath BuildPath()
        {
            // About 8 km at 28 m/s: a bit under 5 minutes of flight plus the boss fight.
            return new RailPath(UnityEngine.Vector3.zero)
                .Straight(900f)
                .Turn(90f, 120f)
                .Straight(1000f)
                .Turn(-90f, 120f)
                .Straight(800f)
                .Turn(-90f, 150f)
                .Straight(1000f)
                .Turn(60f, 140f)
                .Straight(900f)
                .Turn(30f, 140f)
                .Straight(1100f)
                .Turn(-90f, 120f)
                .Straight(900f);
        }

        public static float FlightSeconds(RailPath path) => path.Length / RailSpeed;

        /// <summary>Position on the rail with a sideways and vertical offset (relative to the rail height).</summary>
        public static UnityEngine.Vector3 PointOnRail(RailPath path, float distance, float lateral, float height)
        {
            var pose = path.Evaluate(distance);
            return pose.Position + pose.Right * lateral + UnityEngine.Vector3.up * (AnchorHeight + height);
        }

        /// <summary>Lane limits used for pickups dropped by enemies, so they are always reachable.</summary>
        public const float LaneHalfWidth = 8f, LaneMinY = -4f, LaneMaxY = 5f;

        public static UnityEngine.Vector2 ClampToLane(float lateral, float height)
        {
            return new UnityEngine.Vector2(
                Math.Max(-LaneHalfWidth, Math.Min(LaneHalfWidth, lateral)),
                Math.Max(LaneMinY, Math.Min(LaneMaxY, height)));
        }

        /// <summary>Checkpoints at roughly one third and two thirds of the rail.</summary>
        public static CheckpointTracker BuildCheckpoints(RailPath path)
        {
            return new CheckpointTracker(path.Length * 0.36f, path.Length * 0.68f);
        }

        /// <summary>Rail distance for the debug keys 0..3 (start, checkpoint 1, checkpoint 2, boss).</summary>
        public static float JumpDistance(int key, RailPath path, CheckpointTracker checkpoints)
        {
            switch (key)
            {
                case 0: return 0f;
                case 1: return checkpoints.GetDistance(0);
                case 2: return checkpoints.GetDistance(1);
                default: return path.Length - BossApproach;
            }
        }
    }
}
