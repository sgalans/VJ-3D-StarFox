using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Obstacle: a tall wall that slides across the lane. Fly round it through the gap.</summary>
    public class SlidingWall : MonoBehaviour
    {
        Transform wall;
        float t;

        public static SlidingWall Create(Transform parent, Vector3 groundPosition, float yaw, float phase)
        {
            var root = new GameObject("SlidingWall");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(groundPosition, Quaternion.Euler(0f, yaw, 0f));
            root.AddComponent<Obstacle>().contactDamage = 15;

            // Rails on the ground on both sides show where it moves.
            GameAssets.Primitive(PrimitiveType.Cube, "Track", new Color(0.2f, 0.2f, 0.22f), root.transform, new Vector3(0f, 0.15f, 0f), new Vector3(26f, 0.3f, 2.6f));

            var w = GameAssets.Primitive(PrimitiveType.Cube, "Wall", new Color(0.9f, 0.75f, 0.15f), root.transform, new Vector3(0f, 7.5f, 0f), new Vector3(8f, 15f, 1.6f), keepCollider: true);
            GameAssets.Primitive(PrimitiveType.Cube, "Stripe", new Color(0.12f, 0.12f, 0.12f), w.transform, new Vector3(0f, 0f, -0.55f), new Vector3(1.02f, 0.12f, 0.2f));

            var s = root.AddComponent<SlidingWall>();
            s.wall = w.transform;
            s.t = phase;
            return s;
        }

        void Update()
        {
            t += Time.deltaTime;
            var p = wall.localPosition;
            p.x = Mathf.Sin(t * 1.1f) * 9f;
            wall.localPosition = p;
        }
    }
}
