using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Collectable item floating in the lane. Supply Ring restores part of the shield,
    /// Laser upgrade improves the laser (lost on death), Bomb gives one more bomb.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        public const int SupplyRingShield = 30;

        public PickupKind Kind { get; private set; }

        float railDistance;
        Transform visual;
        float t;
        bool taken;

        /// <summary>Drops a pickup from an enemy at rail coordinates. It is moved into the lane and a little ahead of the player so it can be caught.</summary>
        public static Pickup Drop(PickupKind kind, float railDistance, float lateral, float height)
        {
            var gm = GameManager.Instance;
            if (kind == PickupKind.None || gm == null) return null;
            railDistance = Mathf.Max(railDistance, gm.Distance + 30f);
            Vector2 lane = LevelLayout.ClampToLane(lateral, height);
            return Spawn(kind, gm.Path, railDistance, lane.x, lane.y, GameManager.DynamicRoot);
        }

        public static Pickup Spawn(PickupKind kind, RailPath path, float railDistance, float lateral, float height, Transform parent)
        {
            var pose = path.Evaluate(railDistance);
            var root = new GameObject("Pickup_" + kind);
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(LevelLayout.PointOnRail(path, railDistance, lateral, height), Quaternion.Euler(0f, pose.Yaw, 0f));

            var visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);
            switch (kind)
            {
                case PickupKind.SupplyRing:
                    // Silver ring standing across the lane: fly through it.
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * Mathf.PI * 2f / 14f;
                        var seg = GameAssets.Primitive(PrimitiveType.Cube, "RingSeg", new Color(0.85f, 0.88f, 0.95f), visual,
                            new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 2f, new Vector3(0.35f, 0.9f, 0.35f));
                        seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                    }
                    break;
                case PickupKind.LaserUpgrade:
                    GameAssets.Primitive(PrimitiveType.Capsule, "Core", new Color(0.2f, 0.55f, 1f), visual, Vector3.zero, new Vector3(0.8f, 0.9f, 0.8f));
                    var w1 = GameAssets.Primitive(PrimitiveType.Cube, "WingL", new Color(0.7f, 0.85f, 1f), visual, new Vector3(-0.7f, 0f, 0f), new Vector3(0.9f, 0.12f, 0.5f));
                    w1.transform.localRotation = Quaternion.Euler(0f, 0f, 20f);
                    var w2 = GameAssets.Primitive(PrimitiveType.Cube, "WingR", new Color(0.7f, 0.85f, 1f), visual, new Vector3(0.7f, 0f, 0f), new Vector3(0.9f, 0.12f, 0.5f));
                    w2.transform.localRotation = Quaternion.Euler(0f, 0f, -20f);
                    break;
                default:
                    GameAssets.Primitive(PrimitiveType.Sphere, "Core", new Color(1f, 0.3f, 0.9f), visual, Vector3.zero, Vector3.one * 1.3f);
                    GameAssets.Primitive(PrimitiveType.Cube, "Band", new Color(1f, 0.85f, 0.2f), visual, Vector3.zero, new Vector3(1.6f, 0.25f, 0.25f));
                    break;
            }

            var col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = kind == PickupKind.SupplyRing ? 2.6f : 2f;

            var p = root.AddComponent<Pickup>();
            p.Kind = kind;
            p.railDistance = railDistance;
            p.visual = visual;
            return p;
        }

        void Update()
        {
            t += Time.deltaTime;
            if (Kind == PickupKind.SupplyRing) visual.localRotation = Quaternion.Euler(0f, 0f, t * 60f);
            else visual.localRotation = Quaternion.Euler(0f, t * 140f, 0f);
            visual.localPosition = new Vector3(0f, Mathf.Sin(t * 2.5f) * 0.25f, 0f);

            var gm = GameManager.Instance;
            if (gm != null && gm.Distance > railDistance + 20f) Destroy(gameObject); // missed it
        }

        void OnTriggerEnter(Collider other)
        {
            if (taken) return;
            var ship = other.GetComponentInParent<PlayerShip>();
            if (ship == null || !ship.Alive || GameManager.Instance == null) return;
            taken = true;
            GameManager.Instance.CollectPickup(Kind, transform.position);
            Destroy(gameObject);
        }
    }
}
