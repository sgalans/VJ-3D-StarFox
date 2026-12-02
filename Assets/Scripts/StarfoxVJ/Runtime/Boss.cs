using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// End-of-level boss (placeholder shape). Hovers in front of the stopped rail, weaving around.
    /// Phase 1: 3-shot spreads. Phase 2 (below half health): faster aimed shots plus rings of shots.
    /// </summary>
    public class Boss : MonoBehaviour
    {
        public const int MaxHealth = 140;

        public Damageable Damageable { get; private set; }
        public bool Active { get; private set; }
        public float HealthFraction => Damageable != null && Damageable.Health != null ? Damageable.Health.Fraction : 1f;

        Vector3 home;
        Quaternion facing;
        float t;
        float spreadTimer = 2f;
        float ringTimer = 4f;
        Transform wings;
        bool enraged;

        public static Boss Create(Transform parent, Vector3 position, Quaternion facing)
        {
            var root = new GameObject("Boss");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(position, facing);

            GameAssets.Primitive(PrimitiveType.Cube, "Hull", new Color(0.3f, 0.3f, 0.38f), root.transform, Vector3.zero, new Vector3(8f, 3f, 5f));
            GameAssets.Primitive(PrimitiveType.Sphere, "Core", new Color(1f, 0.2f, 0.3f), root.transform, new Vector3(0f, 0f, -2.4f), new Vector3(2.6f, 2.6f, 2.6f));
            var wings = new GameObject("Wings").transform;
            wings.SetParent(root.transform, false);
            GameAssets.Primitive(PrimitiveType.Cube, "WingL", new Color(0.55f, 0.15f, 0.6f), wings, new Vector3(-7f, 0f, 0f), new Vector3(6f, 0.6f, 3f));
            GameAssets.Primitive(PrimitiveType.Cube, "WingR", new Color(0.55f, 0.15f, 0.6f), wings, new Vector3(7f, 0f, 0f), new Vector3(6f, 0.6f, 3f));
            GameAssets.Primitive(PrimitiveType.Cube, "Tower", new Color(0.55f, 0.15f, 0.6f), root.transform, new Vector3(0f, 2.5f, 0.5f), new Vector3(1.5f, 2.5f, 2f));

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(20f, 4f, 5.5f);

            var dmg = root.AddComponent<Damageable>();
            dmg.Init(MaxHealth, Team.Enemy, 14f);
            dmg.destroyOnDeath = false;
            dmg.contactDamage = 20;

            var boss = root.AddComponent<Boss>();
            boss.Damageable = dmg;
            boss.home = position;
            boss.facing = facing;
            boss.wings = wings;
            dmg.Died += boss.OnDied;
            return boss;
        }

        public void Activate()
        {
            if (Active) return;
            Active = true;
            Sfx.Play(Sfx.Alarm, 0.7f);
        }

        void Update()
        {
            if (!Active) return;
            float dt = Time.deltaTime;
            t += dt;
            var gm = GameManager.Instance;

            if (!enraged && HealthFraction < 0.5f)
            {
                enraged = true;
                Sfx.Play(Sfx.Alarm, 0.7f, 1.2f);
            }

            float speed = enraged ? 1.6f : 1f;
            Vector3 right = facing * Vector3.right;
            Vector3 up = Vector3.up;
            transform.position = home + right * Mathf.Sin(t * 0.55f * speed) * 9f + up * Mathf.Sin(t * 1.1f * speed) * 3f;
            wings.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2f * speed) * 15f);

            if (gm == null || !gm.PlayerCanBeTargeted) return;
            Vector3 target = gm.Player.transform.position;
            Vector3 toPlayer = target - transform.position;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-toPlayer) , 1f - Mathf.Exp(-2f * dt));

            spreadTimer -= dt;
            if (spreadTimer <= 0f)
            {
                spreadTimer = enraged ? 0.75f : 1.4f;
                Vector3 origin = transform.position + toPlayer.normalized * 3f;
                int shots = enraged ? 1 : 3;
                for (int i = 0; i < shots; i++)
                {
                    float angle = (i - (shots - 1) * 0.5f) * 8f;
                    Vector3 dir = Quaternion.AngleAxis(angle, Vector3.up) * (target - origin);
                    Projectile.Spawn(origin, dir, enraged ? 60f : 45f, Vector3.zero, 10, Team.Enemy, new Color(1f, 0.3f, 0.9f), 0.6f, 1.6f, 4f);
                }
                Sfx.Play(Sfx.EnemyShot, 0.7f, 0.8f);
            }

            if (!enraged) return;
            ringTimer -= dt;
            if (ringTimer <= 0f)
            {
                ringTimer = 3.5f;
                Vector3 forward = toPlayer.normalized;
                Vector3 side = Vector3.Cross(forward, Vector3.up).normalized;
                for (int i = 0; i < 10; i++)
                {
                    float a = i * Mathf.PI * 2f / 10f;
                    Vector3 offset = (side * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a)) * 6f;
                    Vector3 origin = transform.position + offset;
                    Projectile.Spawn(origin, forward, 38f, Vector3.zero, 8, Team.Enemy, new Color(1f, 0.6f, 0.1f), 0.6f, 1.2f, 5f);
                }
                Sfx.Play(Sfx.EnemyShot, 0.8f, 0.6f);
            }
        }

        void OnDied(Damageable d)
        {
            Active = false;
            gameObject.SetActive(false);
            if (GameManager.Instance != null) GameManager.Instance.OnBossDefeated(transform.position);
        }
    }
}
