using UnityEngine;

// Un tret enemic: avança en línia recta i, si toca la nau del jugador, li treu escut.
// Com el làser, a cada fotograma llancem un raig que cobreix el tros recorregut
// perquè no travessi la nau sense detectar-la.
// Si la nau està fent un barrel roll, el tret hi rebota i ja no fa mal.
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 150f;     // igual de ràpid que el làser de la nau
    public float lifetime = 4f;
    public int damage = 10;
    public GameObject hitEffect;      // espurnes en tocar la nau o qualsevol cosa sòlida
    public GameObject bounceEffect;   // espurnes en rebotar al barrel roll
    public float bounceSpeed = 200f;  // quan rebota surt més ràpid, perquè es vegi el cop

    bool bounced = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float step = speed * Time.deltaTime;

        // Aquí sí que tenim en compte els triggers (Collide), perquè la hitbox
        // de la nau del jugador és un trigger.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            if (Hit(hit))
                return;
        }

        transform.position += transform.forward * step;
    }

    // Retorna true si el tret s'ha destruït o ha canviat de direcció.
    bool Hit(RaycastHit hit)
    {
        PlayerHealth player = hit.collider.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            // Un tret que ja ha rebotat no pot tornar a tocar la nau.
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

        // Els altres triggers (per exemple, objectes recollibles) no l'aturen,
        // però sí qualsevol cosa sòlida com un edifici.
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

    // El tret surt cap endavant i amunt, una mica a l'atzar cap a un costat, perquè
    // no tots rebotin igual.
    void Bounce(Transform ship)
    {
        bounced = true;
        speed = bounceSpeed;
        AudioManager.Play(Sfx.ShotDeflect);

        Vector3 direction = ship.forward + ship.up * Random.Range(0.3f, 1f) + ship.right * Random.Range(-1f, 1f);
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
