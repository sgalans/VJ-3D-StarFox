using StarfoxVJ.Logic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarfoxVJ
{
    /// <summary>
    /// The player's ship. It is a child of the rail anchor and only moves inside a rectangle
    /// around the rail (X/Y). WASD moves it, the mouse aims, left click fires lasers,
    /// right click fires a bomb, Space (or Q/E) does a barrel roll.
    /// </summary>
    public class PlayerShip : MonoBehaviour, IHittable
    {
        public static readonly Vector2 HalfBounds = new Vector2(9f, 5.5f);
        public const float MinY = -5f;          // relative to the rail (rail is 7 m above ground)
        public const float MoveSpeed = 15f;
        public const float AimDistance = 70f;
        public const float FireInterval = 0.13f;
        public const float HitInvulnerability = 0.8f;
        public const float LaserSpeed = 160f;
        public const float BombSpeed = 70f;

        public Team Team => Team.Player;
        public bool Controllable { get; set; }
        public bool Alive { get; private set; } = true;
        public Vector2 LocalOffset => offset;
        public Vector3 AimPoint { get; private set; }
        public Vector2 AimScreenPosition { get; private set; }
        public BarrelRoll Roll { get; } = new BarrelRoll();

        GameManager game;
        Camera cam;
        Transform visual;
        Renderer[] visualRenderers;
        Vector2 offset;
        float bank;
        float pitch;
        float fireTimer;
        float invulnerableTimer;
        int fireSide;

        public void Init(GameManager manager, Camera camera)
        {
            game = manager;
            cam = camera;

            var body = new GameObject("Body");
            body.transform.SetParent(transform, false);
            GameAssets.CreateShipVisual(body.transform, 2.6f);
            visual = body.transform;
            visualRenderers = GetComponentsInChildren<Renderer>();

            var col = gameObject.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 0.7f, 2.4f);
            var rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            ResetShip();
        }

        /// <summary>Puts a fresh ship in the middle of the rail.</summary>
        public void ResetShip()
        {
            offset = Vector2.zero;
            bank = 0f;
            pitch = 0f;
            fireTimer = 0f;
            invulnerableTimer = 1.5f; // short grace period after (re)spawning
            Roll.Cancel();
            Alive = true;
            Controllable = true;
            visual.gameObject.SetActive(true);
            GetComponent<Collider>().enabled = true;
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            visual.localRotation = Quaternion.identity;
        }

        void Update()
        {
            if (!Alive) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return; // paused

            Roll.Tick(dt);
            if (invulnerableTimer > 0f) invulnerableTimer -= dt;

            Vector2 input = Vector2.zero;
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (Controllable && kb != null)
            {
                if (kb.aKey.isPressed) input.x -= 1f;
                if (kb.dKey.isPressed) input.x += 1f;
                if (kb.sKey.isPressed) input.y -= 1f;
                if (kb.wKey.isPressed) input.y += 1f;

                int rollDir = 0;
                if (kb.spaceKey.wasPressedThisFrame) rollDir = input.x < 0f ? -1 : 1;
                if (kb.qKey.wasPressedThisFrame) rollDir = -1;
                if (kb.eKey.wasPressedThisFrame) rollDir = 1;
                if (rollDir != 0 && Roll.TryStart(rollDir)) Sfx.Play(Sfx.Roll, 0.8f);
            }
            if (input.sqrMagnitude > 1f) input.Normalize();

            // Movement inside the rail rectangle. A roll also gives a sideways dash.
            Vector2 velocity = input * MoveSpeed;
            if (Roll.IsRolling) velocity.x += Roll.Direction * MoveSpeed * 0.9f;
            offset += velocity * dt;
            offset.x = Mathf.Clamp(offset.x, -HalfBounds.x, HalfBounds.x);
            offset.y = Mathf.Clamp(offset.y, MinY, HalfBounds.y);
            transform.localPosition = new Vector3(offset.x, offset.y, 0f);

            // Aim with the mouse: the point 70 m along the ray under the cursor.
            Vector2 screen = mouse != null ? mouse.position.ReadValue() : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            AimScreenPosition = screen;
            if (cam != null)
            {
                Ray ray = cam.ScreenPointToRay(screen);
                AimPoint = ray.GetPoint(AimDistance);
            }
            else
            {
                AimPoint = transform.position + transform.parent.forward * AimDistance;
            }

            Vector3 aimDir = AimPoint - transform.position;
            if (aimDir.sqrMagnitude > 0.01f)
            {
                var look = Quaternion.LookRotation(aimDir, transform.parent.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-12f * dt));
            }

            // Bank into turns, tilt with vertical movement, spin while rolling.
            bank = Mathf.Lerp(bank, -input.x * 40f, 1f - Mathf.Exp(-8f * dt));
            pitch = Mathf.Lerp(pitch, -input.y * 12f, 1f - Mathf.Exp(-8f * dt));
            float rollAngle = Roll.IsRolling ? -Roll.Direction * 360f * EaseInOut(Roll.Progress) : 0f;
            visual.localRotation = Quaternion.Euler(pitch, 0f, bank + rollAngle);

            // Blink while invulnerable after a hit.
            bool blinkOff = invulnerableTimer > 0f && Mathf.Repeat(Time.time * 14f, 1f) < 0.5f;
            foreach (var r in visualRenderers) if (r != null) r.enabled = !blinkOff;

            if (!Controllable || mouse == null) return;

            fireTimer -= dt;
            if (mouse.leftButton.isPressed && fireTimer <= 0f)
            {
                FireLaser();
                fireTimer = FireInterval;
            }
            if (mouse.rightButton.wasPressedThisFrame) FireBomb();
        }

        static float EaseInOut(float k) => k * k * (3f - 2f * k);

        void FireLaser()
        {
            int level = game.Stats.LaserLevel;
            Color color = level >= 2 ? new Color(0.4f, 0.7f, 1f) : new Color(0.3f, 1f, 0.35f);
            int damage = level >= 2 ? 2 : 1;
            float thickness = level >= 2 ? 0.28f : 0.18f;
            Vector3 inherit = game.RailVelocity;

            if (level == 0)
            {
                // Single laser, alternating wing tips.
                fireSide = 1 - fireSide;
                Vector3 origin = transform.position + transform.forward * 1.6f + transform.right * (fireSide == 0 ? -0.6f : 0.6f);
                Projectile.Spawn(origin, AimPoint - origin, LaserSpeed, inherit, damage, Team.Player, color, thickness);
            }
            else
            {
                foreach (float side in new[] { -0.9f, 0.9f })
                {
                    Vector3 origin = transform.position + transform.forward * 1.6f + transform.right * side;
                    Projectile.Spawn(origin, AimPoint - origin, LaserSpeed, inherit, damage, Team.Player, color, thickness);
                }
            }
            Sfx.Play(Sfx.Laser, 0.35f, Random.Range(0.95f, 1.05f));
        }

        void FireBomb()
        {
            if (!game.Stats.TryUseBomb()) { Sfx.Play(Sfx.Click, 0.6f, 0.5f); return; }
            Bomb.Spawn(transform.position + transform.forward * 2f, AimPoint, BombSpeed, game.RailVelocity);
            Sfx.Play(Sfx.BombLaunch, 0.8f);
            game.RefreshHud();
        }

        public void Hit(int damage, Vector3 point)
        {
            if (!Alive || Roll.IsInvulnerable || invulnerableTimer > 0f || game.IsInvincible) return;
            if (game.CurrentState != GameManager.State.Playing) return;
            invulnerableTimer = HitInvulnerability;
            bool destroyed = game.Stats.TakeDamage(damage);
            Sfx.Play(Sfx.ShipHit, 0.9f);
            game.Shake(0.35f);
            game.RefreshHud();
            if (destroyed) game.OnPlayerDestroyed();
        }

        void OnTriggerEnter(Collider other) => CheckContact(other);
        void OnTriggerStay(Collider other) => CheckContact(other);

        void CheckContact(Collider other)
        {
            if (!Alive) return;
            var obstacle = other.GetComponentInParent<Obstacle>();
            if (obstacle != null)
            {
                bool wasVulnerable = invulnerableTimer <= 0f && !Roll.IsInvulnerable;
                Hit(obstacle.contactDamage, transform.position);
                if (wasVulnerable) Explosion.Spawn(transform.position, 1.2f, new Color(1f, 0.8f, 0.3f), 4);
                return;
            }
            var enemy = other.GetComponentInParent<Damageable>();
            if (enemy != null && enemy.Team != Team.Player)
            {
                Hit(enemy.contactDamage, transform.position);
            }
        }

        /// <summary>Blows the ship up (death sequence is run by the GameManager).</summary>
        public void Explode()
        {
            Alive = false;
            Controllable = false;
            GetComponent<Collider>().enabled = false;
            visual.gameObject.SetActive(false);
            Explosion.Spawn(transform.position, 5f, new Color(1f, 0.55f, 0.1f), 14);
            Sfx.Play(Sfx.BigExplosion, 1f);
        }
    }
}
