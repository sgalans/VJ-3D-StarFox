using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Enemy fighter. Flies down the rail towards the player in formation, weaving from side to side
    /// and firing now and then. It moves in rail coordinates, so formations follow the curves.
    /// </summary>
    public class Fighter : MonoBehaviour
    {
        public const float Speed = 18f;

        float railDistance;
        float baseLateral, baseHeight, phase, t;
        float fireTimer;
        PickupKind drop;

        /// <summary>Spawns a V formation of five fighters ahead of the player. The leader carries <paramref name="leaderDrop"/>.</summary>
        public static void SpawnSquadron(float aheadDistance, PickupKind leaderDrop, int seed)
        {
            var gm = GameManager.Instance;
            var rng = new System.Random(seed);
            float centre = (float)(rng.NextDouble() * 6.0 - 3.0);
            float height = (float)(rng.NextDouble() * 4.0 - 1.0);
            Vector3[] slots = { new Vector3(0f, 0f, 0f), new Vector3(-3.5f, -0.6f, 6f), new Vector3(3.5f, -0.6f, 6f), new Vector3(-7f, -1.2f, 12f), new Vector3(7f, -1.2f, 12f) };
            for (int i = 0; i < slots.Length; i++)
            {
                Create(gm.Distance + aheadDistance + slots[i].z, centre + slots[i].x, height + slots[i].y, i * 0.4f, i == 0 ? leaderDrop : PickupKind.None);
            }
        }

        static Fighter Create(float s, float lateral, float height, float phase, PickupKind drop)
        {
            var root = new GameObject("Fighter");
            root.transform.SetParent(GameManager.DynamicRoot, false);

            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            GameAssets.Primitive(PrimitiveType.Cube, "Hull", new Color(0.25f, 0.25f, 0.3f), body, Vector3.zero, new Vector3(0.7f, 0.5f, 2.2f));
            GameAssets.Primitive(PrimitiveType.Cube, "Wings", new Color(0.85f, 0.35f, 0.15f), body, new Vector3(0f, 0f, -0.3f), new Vector3(3.4f, 0.12f, 0.9f));
            GameAssets.Primitive(PrimitiveType.Sphere, "Eye", new Color(1f, 0.9f, 0.2f), body, new Vector3(0f, 0.2f, 0.7f), new Vector3(0.4f, 0.3f, 0.5f));

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(3.4f, 0.8f, 2.4f);

            var dmg = root.AddComponent<Damageable>();
            dmg.Init(2, Team.Enemy, 2.5f);
            dmg.contactDamage = 12;

            var f = root.AddComponent<Fighter>();
            f.railDistance = s;
            f.baseLateral = lateral;
            f.baseHeight = height;
            f.phase = phase;
            f.drop = drop;
            f.fireTimer = Random.Range(1.2f, 3f);
            dmg.Died += f.OnDied;
            f.Place(0f);
            return f;
        }

        void Place(float bankDegrees)
        {
            var gm = GameManager.Instance;
            float lateral = baseLateral + Mathf.Sin(t * 2f + phase) * 2.5f;
            float height = baseHeight + Mathf.Sin(t * 1.3f + phase) * 0.8f;
            var pose = gm.Path.Evaluate(railDistance);
            transform.position = LevelLayout.PointOnRail(gm.Path, railDistance, lateral, height);
            // Face the player (backwards along the rail) and bank with the weave.
            transform.rotation = Quaternion.LookRotation(-pose.Forward) * Quaternion.Euler(0f, 0f, bankDegrees);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            float dt = Time.deltaTime;
            t += dt;
            railDistance -= Speed * dt;
            Place(Mathf.Cos(t * 2f + phase) * 35f);

            if (railDistance < gm.Distance - 20f) { Destroy(gameObject); return; }

            float ahead = railDistance - gm.Distance;
            fireTimer -= dt;
            if (fireTimer <= 0f && ahead > 30f && ahead < 150f && gm.PlayerCanBeTargeted)
            {
                fireTimer = Random.Range(2.2f, 3.8f);
                Vector3 target = gm.Player.transform.position;
                Vector3 origin = transform.position + transform.forward * 1.6f;
                Projectile.Spawn(origin, target - origin, 55f, Vector3.zero, 6, Team.Enemy, new Color(1f, 0.45f, 0.1f), 0.3f, 1.4f, 3f);
                Sfx.Play(Sfx.EnemyShot, 0.35f, 1.3f);
            }
        }

        void OnDied(Damageable d)
        {
            float lateral = baseLateral + Mathf.Sin(t * 2f + phase) * 2.5f;
            Pickup.Drop(drop, railDistance, lateral, baseHeight);
        }
    }
}
