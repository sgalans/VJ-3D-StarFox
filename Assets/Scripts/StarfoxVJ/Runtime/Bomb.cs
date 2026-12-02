using System;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Smart bomb: flies to the reticle and explodes, damaging everything around and clearing enemy lasers.</summary>
    public class Bomb : MonoBehaviour
    {
        public const float Radius = 14f;
        public const int Damage = 12;

        Vector3 velocity;
        float fuse;
        bool exploded;

        public static Bomb Spawn(Vector3 position, Vector3 target, float speed, Vector3 inheritedVelocity)
        {
            Vector3 dir = target - position;
            float dist = dir.magnitude;
            if (dist < 0.01f) { dir = Vector3.forward; dist = 1f; }
            dir /= dist;

            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Bomb";
            go.transform.SetParent(GameManager.DynamicRoot, true);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * 0.7f;
            go.GetComponent<Renderer>().sharedMaterial = GameAssets.Mat(new Color(1f, 0.3f, 0.9f));
            go.GetComponent<Collider>().isTrigger = true;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var b = go.AddComponent<Bomb>();
            b.velocity = dir * speed + inheritedVelocity;
            b.fuse = Mathf.Clamp(dist / speed, 0.3f, 1.8f);
            return b;
        }

        void Update()
        {
            transform.position += velocity * Time.deltaTime;
            fuse -= Time.deltaTime;
            if (fuse <= 0f) Explode();
        }

        void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponentInParent<IHittable>();
            if (target != null && target.Team != Team.Player) { Explode(); return; }
            if (other.GetComponentInParent<Obstacle>() != null) Explode();
        }

        void Explode()
        {
            if (exploded) return;
            exploded = true;
            Vector3 c = transform.position;
            Explosion.Spawn(c, Radius, new Color(1f, 0.45f, 0.9f), 14);
            Sfx.Play(Sfx.BigExplosion, 1f, 0.8f);
            if (GameManager.Instance != null) GameManager.Instance.Shake(0.6f);

            var done = new System.Collections.Generic.HashSet<IHittable>();
            foreach (var col in Physics.OverlapSphere(c, Radius, ~0, QueryTriggerInteraction.Collide))
            {
                var p = col.GetComponent<Projectile>();
                if (p != null && p.Team == Team.Enemy) { p.Cancel(); continue; }
                var h = col.GetComponentInParent<IHittable>();
                if (h == null || h.Team == Team.Player || !done.Add(h)) continue;
                h.Hit(Damage, c);
            }
            Destroy(gameObject);
        }
    }
}
