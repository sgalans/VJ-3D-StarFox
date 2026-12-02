using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Obstacle: a long beam spinning around the rail, like a windmill blade across the lane.</summary>
    public class SpinningBar : MonoBehaviour
    {
        Transform pivot;
        float speed;

        public static SpinningBar Create(Transform parent, Vector3 hubPosition, float yaw, float degreesPerSecond)
        {
            var root = new GameObject("SpinningBar");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(hubPosition, Quaternion.Euler(0f, yaw, 0f));
            root.AddComponent<Obstacle>().contactDamage = 15;

            GameAssets.Primitive(PrimitiveType.Cylinder, "Hub", new Color(0.3f, 0.3f, 0.3f), root.transform, new Vector3(0f, 0f, 0.9f), new Vector3(1.6f, 0.5f, 1.6f))
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var pivot = new GameObject("Pivot").transform;
            pivot.SetParent(root.transform, false);
            GameAssets.Primitive(PrimitiveType.Cube, "Beam", new Color(0.85f, 0.2f, 0.2f), pivot, Vector3.zero, new Vector3(24f, 1.3f, 1.3f), keepCollider: true);
            GameAssets.Primitive(PrimitiveType.Cube, "TipL", new Color(1f, 1f, 1f), pivot, new Vector3(-11.5f, 0f, 0f), new Vector3(1f, 1.5f, 1.5f));
            GameAssets.Primitive(PrimitiveType.Cube, "TipR", new Color(1f, 1f, 1f), pivot, new Vector3(11.5f, 0f, 0f), new Vector3(1f, 1.5f, 1.5f));

            var s = root.AddComponent<SpinningBar>();
            s.pivot = pivot;
            s.speed = degreesPerSecond;
            return s;
        }

        void Update()
        {
            pivot.Rotate(0f, 0f, speed * Time.deltaTime, Space.Self);
        }
    }
}
