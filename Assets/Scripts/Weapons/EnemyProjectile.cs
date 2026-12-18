using UnityEngine;

// Tret enemic. Com el làser, fa servir un raig per no travessar la nau.
// Si la nau fa un barrel roll, el tret rebota.
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 150f;
    public float lifetime = 4f;
    public int damage = 10;
    public GameObject hitEffect;
    public GameObject bounceEffect;
    public float bounceSpeed = 200f;

    bool bounced = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float step = speed * Time.deltaTime;

        // Aquí sí que comptem els triggers, perquè la hitbox de la nau ho és.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            if (Hit(hit))
                return;
        }

        transform.position += transform.forward * step;
    }

    // Retorna true si el tret s'ha destruït o ha rebotat.
    bool Hit(RaycastHit hit)
    {
        PlayerHealth player = hit.collider.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            if (bounced)
                return false;

            if (player.GetComponent<BarrelRoll>().IsRolling())
            {
                Instantiate(bounceEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Bounce(player.transform);
                return true;
            }

            player.TakeDamage(damage);
            Explode(hit);
            return true;
        }

        // Els altres triggers no l'aturen, però sí qualsevol cosa sòlida.
        if (!hit.collider.isTrigger)
        {
            Explode(hit);
            return true;
        }

        return false;
    }

    void Explode(RaycastHit hit)
    {
        Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(gameObject);
    }

    // Rebota amunt i una mica a l'atzar cap a un costat.
    void Bounce(Transform ship)
    {
        bounced = true;
        speed = bounceSpeed;
        AudioManager.Play(Sfx.ShotDeflect);

        Vector3 direction = ship.forward + ship.up * Random.Range(0.3f, 1f) + ship.right * Random.Range(-1f, 1f);
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
