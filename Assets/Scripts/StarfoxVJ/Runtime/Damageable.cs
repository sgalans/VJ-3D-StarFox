using System;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Enemies, the boss and destructible objects.</summary>
    public class Damageable : MonoBehaviour, IHittable
    {
        public Team team = Team.Enemy;
        public float explosionSize = 3f;
        public int contactDamage = 10;
        public bool destroyOnDeath = true;

        public Health Health { get; private set; }
        public Team Team => team;

        public event Action<Damageable> Died;
        public event Action<Damageable> Damaged;

        Renderer[] renderers;
        Material[] originalMaterials;
        float flashTimer;

        public void Init(int hitPoints, Team owner, float explosion)
        {
            Health = new Health(hitPoints);
            team = owner;
            explosionSize = explosion;
            CacheRenderers();
        }

        public void CacheRenderers()
        {
            renderers = GetComponentsInChildren<Renderer>();
            originalMaterials = new Material[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) originalMaterials[i] = renderers[i].sharedMaterial;
        }

        public void Hit(int damage, Vector3 point)
        {
            if (Health == null) Init(1, team, explosionSize);
            if (Health.IsDead) return;

            bool killed = Health.Damage(damage);
            Damaged?.Invoke(this);

            if (!killed)
            {
                Flash();
                Sfx.Play(Sfx.Hit, 0.5f, UnityEngine.Random.Range(0.9f, 1.2f));
                return;
            }

            if (team == Team.Enemy && GameManager.Instance != null) GameManager.Instance.AddHit();
            Explosion.Spawn(transform.position, explosionSize, new Color(1f, 0.6f, 0.15f));
            Sfx.Play(explosionSize > 6f ? Sfx.BigExplosion : Sfx.Explosion, 0.8f, UnityEngine.Random.Range(0.9f, 1.1f));
            Died?.Invoke(this);
            if (destroyOnDeath) Destroy(gameObject);
        }

        void Flash()
        {
            if (renderers == null) return;
            flashTimer = 0.08f;
            var white = GameAssets.Mat(Color.white);
            foreach (var r in renderers) if (r != null) r.sharedMaterial = white;
        }

        void Update()
        {
            if (flashTimer <= 0f) return;
            flashTimer -= Time.deltaTime;
            if (flashTimer > 0f) return;
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].sharedMaterial = originalMaterials[i];
        }
    }
}
