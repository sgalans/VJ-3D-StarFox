using System;

namespace StarfoxVJ.Logic
{
    /// <summary>
    /// Remembers which checkpoints (distances along the rail) the player has passed.
    /// </summary>
    public class CheckpointTracker
    {
        readonly float[] distances;

        /// <summary>Index of the last checkpoint passed, or -1 if none.</summary>
        public int LastReached { get; private set; } = -1;

        public int Count => distances.Length;

        public CheckpointTracker(params float[] checkpointDistances)
        {
            distances = checkpointDistances == null ? new float[0] : (float[])checkpointDistances.Clone();
            Array.Sort(distances);
        }

        public float GetDistance(int index) => distances[index];

        /// <summary>Distance where the player restarts after losing a life.</summary>
        public float RespawnDistance => LastReached < 0 ? 0f : distances[LastReached];

        /// <summary>
        /// Call every frame with the current rail distance.
        /// Returns the index of a checkpoint reached this call, or -1.
        /// </summary>
        public int Update(float distance)
        {
            int newlyReached = -1;
            while (LastReached + 1 < distances.Length && distance >= distances[LastReached + 1])
            {
                LastReached++;
                newlyReached = LastReached;
            }
            return newlyReached;
        }

        /// <summary>Used by the debug keys: marks checkpoints up to <paramref name="index"/> as reached (-1 = none).</summary>
        public void SetReached(int index)
        {
            LastReached = Math.Max(-1, Math.Min(index, distances.Length - 1));
        }

        public void Reset() => LastReached = -1;
    }
}
