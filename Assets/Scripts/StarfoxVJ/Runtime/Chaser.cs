using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Enemy ace: overtakes the player from behind, then stays in front of it strafing and firing
    /// bursts, and finally escapes forward if it is not shot down in time. Drops a laser upgrade.
    /// </summary>
    public class Chaser : MonoBehaviour
    {
        enum Phase { Entering, Fighting, Leaving }

        const float EnterTime = 2.5f;
        const float FightTime = 14f;
        const float HoldAhead = 34f;

        Phase phase = Phase.Entering;
        float t, phaseTime;
        float railDistance, lateral, height;
        float burstTimer = 2f;
        int burstLeft;
        float burstGap;
        float leaveSpeed;
        PickupKind drop;

        public static Chaser Spawn(PickupKind drop)
        {
            var gm = GameManager.Instance;
            var root = new GameObject("Chaser");
            root.transform.SetParent(GameManager.DynamicRoot, false);

            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            GameAssets.Primitive(PrimitiveType.Cube, "Hull", new Color(0.15f, 0.15f, 0.18f), body, Vector3.zero, new Vector3(1f, 0.6f, 3f));
            var wl = GameAssets.Primitive(PrimitiveType.Cube, "WingL", new Color(0.6f, 0.1f, 0.15f), body, new Vector3(-1.5f, 0f, -0.4f), new Vector3(2.4f, 0.12f, 1.4f));
            wl.transform.localRotation = Quaternion.Euler(0f, -25f, -10f);
            var wr = GameAssets.Primitive(PrimitiveType.Cube, "WingR", new Color(0.6f, 0.1f, 0.15f), body, new Vector3(1.5f, 0f, -0.4f), new Vector3(2.4f, 0.12f, 1.4f));
            wr.transform.localRotation = Quaternion.Euler(0f, 25f, 10f);
            GameAssets.Primitive(PrimitiveType.Sphere, "Cockpit", new Color(0.3f, 1f, 0.6f), body, new Vector3(0f, 0.35f, 0.5f), new Vector3(0.5f, 0.35f, 0.9f));

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(4.4f, 1f, 3.2f);

            var dmg = root.AddComponent<Damageable>();
            dmg.Init(8, Team.Enemy, 4f);
            dmg.contactDamage = 15;

            var c = root.AddComponent<Chaser>();
            c.railDistance = gm.Distance - 25f;
            c.height = 7f;
            c.drop = drop;
            dmg.Died += c.OnDied;
            Sfx.Play(Sfx.Alarm, 0.4f, 1.4f);
            return c;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            float dt = Time.deltaTime;
            t += dt;
            phaseTime += dt;

            float targetLateral = Mathf.Sin(t * 1.2f) * 7f;
            float targetHeight = 1.5f + Mathf.Sin(t * 0.8f) * 3f;

            switch (phase)
            {
                case Phase.Entering:
                {
                    // Pass over the player and settle in front of it.
                    float k = Mathf.Clamp01(phaseTime / EnterTime);
                    float ease = k * k * (3f - 2f * k);
                    railDistance = gm.Distance + Mathf.Lerp(-25f, HoldAhead, ease);
                    lateral = Mathf.Lerp(0f, targetLateral, ease);
                    height = Mathf.Lerp(7f, targetHeight, ease);
                    if (k >= 1f) { phase = Phase.Fighting; phaseTime = 0f; }
                    break;
                }
                case Phase.Fighting:
                    railDistance = gm.Distance + HoldAhead;
                    lateral = targetLateral;
                    height = targetHeight;
                    Shoot(gm, dt);
                    if (phaseTime >= FightTime || gm.CurrentState != GameManager.State.Playing)
                    {
                        phase = Phase.Leaving;
                        phaseTime = 0f;
                        leaveSpeed = gm.CurrentSpeed;
                    }
                    break;
                default:
                    leaveSpeed += 40f * dt;
                    railDistance += leaveSpeed * dt;
                    height += 4f * dt;
                    if (railDistance > gm.Distance + 400f) { Destroy(gameObject); return; }
                    break;
            }

            transform.position = LevelLayout.PointOnRail(gm.Path, railDistance, lateral, height);
            Vector3 look = gm.Player != null && phase != Phase.Leaving ? gm.Player.transform.position - transform.position : gm.RailForward;
            if (look.sqrMagnitude > 0.01f)
            {
                float bank = -Mathf.Cos(t * 1.2f) * 30f;
                transform.rotation = Quaternion.LookRotation(look) * Quaternion.Euler(0f, 0f, bank);
            }
        }

        void Shoot(GameManager gm, float dt)
        {
            if (!gm.PlayerCanBeTargeted) return;
            if (burstLeft > 0)
            {
                burstGap -= dt;
                if (burstGap > 0f) return;
                burstGap = 0.15f;
                burstLeft--;
                Vector3 origin = transform.position + transform.forward * 2f;
                Projectile.Spawn(origin, gm.Player.transform.position - origin, 60f, gm.RailVelocity, 7, Team.Enemy, new Color(0.3f, 1f, 0.6f), 0.3f, 1.6f, 2f);
                Sfx.Play(Sfx.EnemyShot, 0.4f, 1.5f);
                return;
            }
            burstTimer -= dt;
            if (burstTimer <= 0f)
            {
                burstTimer = 2.2f;
                burstLeft = 3;
                burstGap = 0f;
            }
        }

        void OnDied(Damageable d)
        {
            Pickup.Drop(drop, railDistance + 10f, lateral, height);
        }
    }
}
