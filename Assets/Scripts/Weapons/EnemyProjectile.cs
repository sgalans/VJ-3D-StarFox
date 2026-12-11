using UnityEngine;

// Un tret enemic: avança en línia recta i, si toca la nau del jugador, li treu escut.
// Com el làser, a cada fotograma llancem un raig que cobreix el tros recorregut
// perquè no travessi la nau sense detectar-la.
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 40f;      // més lent que el làser perquè el jugador el pugui esquivar
    public float lifetime = 4f;
    public int damage = 10;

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
            if (Hit(hit.collider))
                return;
        }

        transform.position += transform.forward * step;
    }

    // Retorna true si el tret s'ha destruït.
    bool Hit(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return true;
        }

        // Els altres triggers (per exemple, objectes recollibles) no l'aturen,
        // però sí qualsevol cosa sòlida com un edifici.
        if (!other.isTrigger)
        {
            Destroy(gameObject);
            return true;
        }

        return false;
    }
}
