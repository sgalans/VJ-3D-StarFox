using System;
using StarfoxVJ.Logic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>Straight-flying laser bolt.</summary>
    public class Projectile : MonoBehaviour
    {
        Vector3 velocity;
        int damage;
        Team team;
        float life;
        bool spent;

        public Team Team => team;

        public static Projectile Spawn(Vector3 position, Vector3 direction, float speed, Vector3 inheritedVelocity,
            int damage, Team team, Color color, float thickness = 0.18f, float length = 2.4f, float lifetime = 2.5f)
        {
            if (direction.sqrMagnitude < 1e-6f) direction = Vector3.forward;
            direction.Normalize();

            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = team == Team.Player ? "PlayerLaser" : "EnemyLaser";
            go.transform.SetParent(GameManager.DynamicRoot, true);
            go.transform.position = position;
            go.transform.rotation = Quaternion.LookRotation(direction);
            go.transform.localScale = new Vector3(thickness, thickness, length);
            go.GetComponent<Renderer>().sharedMaterial = GameAssets.Mat(color);
            go.GetComponent<Collider>().isTrigger = true;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var p = go.AddComponent<Projectile>();
            p.velocity = direction * speed + inheritedVelocity;
            p.damage = damage;
            p.team = team;
            p.life = lifetime;
            return p;
        }

        void Update()
        {
            transform.position += velocity * Time.deltaTime;
            life -= Time.deltaTime;
            if (life <= 0f) Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            if (spent) return;
            var target = other.GetComponentInParent<IHittable>();
            if (target != null)
            {
                if (target.Team == team) return;
                if (team == Team.Neutral) return;
                target.Hit(damage, transform.position);
                Impact();
                return;
            }
            if (other.GetComponentInParent<Obstacle>() != null) Impact();
        }

        /// <summary>Used by bombs to clear enemy fire.</summary>
        public void Cancel()
        {
            if (spent) return;
            Impact();
        }

        void Impact()
        {
            spent = true;
            Explosion.Spawn(transform.position, 0.8f, team == Team.Player ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 0.4f, 0.3f), 0);
            Destroy(gameObject);
        }
    }
}
