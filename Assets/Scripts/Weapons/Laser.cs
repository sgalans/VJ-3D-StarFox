using UnityEngine;

// Un tret de làser: avança en línia recta i, si toca alguna cosa, li fa mal i desapareix.
// No fem servir un col·lisionador perquè el làser va tan ràpid que en un fotograma
// pot travessar un objecte prim sense que Unity ho detecti. En lloc d'això, a cada
// fotograma llancem un raig que cobreix el tros que el làser acaba de recórrer.
public class Laser : MonoBehaviour
{
    public float speed = 150f;     // metres per segon
    public float lifetime = 2f;    // segons abans de desaparèixer si no toca res
    public int damage = 1;

    [Header("Espurnes")]
    public GameObject hitEffect;       // si toca una cosa que es pot destruir
    public GameObject blockedEffect;   // si toca una cosa que no

    void Start()
    {
        // Si no toca res, l'esborrem al cap d'una estona perquè no se n'acumulin.
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float step = speed * Time.deltaTime;   // metres que avancem en aquest fotograma

        // Mirem si hi ha alguna cosa entre on som i on serem.
        // Ignorem els triggers (la nau, els objectes recollibles...) perquè no són coses sòlides.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Hit(hit);
            return;
        }

        transform.position += transform.forward * step;
    }

    void Hit(RaycastHit hit)
    {
        // Si l'objecte tocat (o algun dels seus pares) té vida, li fem mal.
        // Busquem també als pares perquè el col·lisionador pot ser en un fill del model.
        Target target = hit.collider.GetComponentInParent<Target>();

        // El color de les espurnes diu al jugador si val la pena continuar disparant.
        GameObject effect = blockedEffect;
        if (target != null)
        {
            target.TakeDamage(damage);
            effect = hitEffect;
        }

        // hit.normal és la direcció cap enfora de la superfície, així les espurnes hi reboten.
        Instantiate(effect, hit.point, Quaternion.LookRotation(hit.normal));

        Destroy(gameObject);
    }
}
