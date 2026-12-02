using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Ground cannon: turns towards the player and fires leading shots while it is ahead of the ship.
    /// (Placeholder enemy for step 1; step 2 adds two more enemy types.)
    /// </summary>
    public class Turret : MonoBehaviour
    {
        Transform head;
        float cooldown;
        float railDistance, lateral;
        PickupKind drop;

        public static Turret Create(Transform parent, Vector3 position, Quaternion rotation, float railDistance = 0f, float lateral = 0f, PickupKind drop = PickupKind.None)
        {
            var root = new GameObject("Turret");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(position, rotation);

            GameAssets.Primitive(PrimitiveType.Cylinder, "Base", new Color(0.35f, 0.35f, 0.4f), root.transform, new Vector3(0f, 0.6f, 0f), new Vector3(2.4f, 0.6f, 2.4f));
            var head = new GameObject("Head").transform;
            head.SetParent(root.transform, false);
            head.localPosition = new Vector3(0f, 1.8f, 0f);
            GameAssets.Primitive(PrimitiveType.Sphere, "Dome", new Color(0.75f, 0.2f, 0.2f), head, Vector3.zero, new Vector3(1.8f, 1.4f, 1.8f));
            GameAssets.Primitive(PrimitiveType.Cube, "Barrel", new Color(0.2f, 0.2f, 0.2f), head, new Vector3(0f, 0f, 1.2f), new Vector3(0.35f, 0.35f, 1.8f));

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.4f, 0f);
            col.size = new Vector3(2.6f, 2.8f, 2.6f);

            var dmg = root.AddComponent<Damageable>();
            dmg.Init(3, Team.Enemy, 3.5f);

            var t = root.AddComponent<Turret>();
            t.head = head;
            t.cooldown = Random.Range(0.5f, 1.5f);
            t.railDistance = railDistance;
            t.lateral = lateral;
            t.drop = drop;
            dmg.Died += t.OnDied;
            return t;
        }

        void OnDied(Damageable d)
        {
            Pickup.Drop(drop, railDistance + 15f, lateral, -2f);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.PlayerCanBeTargeted) return;

            Vector3 target = gm.Player.transform.position;
            Vector3 toPlayer = target - head.position;
            float dist = toPlayer.magnitude;
            // Only active while in front of the player and within range.
            bool ahead = Vector3.Dot(gm.RailForward, -toPlayer) > 0f;
            if (!ahead || dist > 120f) return;

            head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(toPlayer), 1f - Mathf.Exp(-6f * Time.deltaTime));

            cooldown -= Time.deltaTime;
            if (cooldown > 0f || dist < 18f) return;
            cooldown = Random.Range(1.3f, 2.2f);

            const float shotSpeed = 65f;
            Vector3 lead = target + gm.RailVelocity * (dist / shotSpeed);
            Vector3 origin = head.position + head.forward * 2f;
            Projectile.Spawn(origin, lead - origin, shotSpeed, Vector3.zero, 8, Team.Enemy, new Color(1f, 0.25f, 0.2f), 0.4f, 1.6f, 3f);
            Sfx.Play(Sfx.EnemyShot, 0.5f);
        }
    }
}
