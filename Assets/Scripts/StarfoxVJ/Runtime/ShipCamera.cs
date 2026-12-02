using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Third-person chase camera that follows the rail and leans towards the ship.</summary>
    public class ShipCamera : MonoBehaviour
    {
        public Transform rail;
        public PlayerShip ship;

        float shake;

        public void AddShake(float amount) => shake = Mathf.Min(1.2f, shake + amount);

        Vector3 DesiredPosition()
        {
            Vector2 o = ship != null ? ship.LocalOffset : Vector2.zero;
            return rail.TransformPoint(new Vector3(o.x * 0.55f, o.y * 0.5f + 2.4f, -13f));
        }

        Quaternion DesiredRotation()
        {
            Vector2 o = ship != null ? ship.LocalOffset : Vector2.zero;
            Vector3 lookAt = rail.TransformPoint(new Vector3(o.x * 0.35f, o.y * 0.35f + 1f, 30f));
            return Quaternion.LookRotation(lookAt - DesiredPosition(), rail.up);
        }

        /// <summary>Jumps straight to the target (after a respawn or debug jump).</summary>
        public void Snap()
        {
            if (rail == null) return;
            transform.position = DesiredPosition();
            transform.rotation = DesiredRotation();
            shake = 0f;
        }

        void LateUpdate()
        {
            if (rail == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            transform.position = Vector3.Lerp(transform.position, DesiredPosition(), 1f - Mathf.Exp(-10f * dt));
            transform.rotation = Quaternion.Slerp(transform.rotation, DesiredRotation(), 1f - Mathf.Exp(-8f * dt));

            if (shake > 0f)
            {
                transform.position += Random.insideUnitSphere * shake * 0.5f;
                shake = Mathf.Max(0f, shake - dt * 2.5f);
            }
        }
    }
}
