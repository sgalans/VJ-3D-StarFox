using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Spins an object (asteroids, menu ship, boss parts).</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 degreesPerSecond = new Vector3(0f, 30f, 0f);
        public bool unscaledTime;

        void Update()
        {
            transform.Rotate(degreesPerSecond * (unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime), Space.Self);
        }
    }
}
