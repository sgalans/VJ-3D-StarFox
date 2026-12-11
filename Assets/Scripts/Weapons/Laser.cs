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
            Hit(hit.collider);
            return;
        }

        transform.position += transform.forward * step;
    }

    void Hit(Collider other)
    {
        // Si l'objecte tocat (o algun dels seus pares) té vida, li fem mal.
        // Busquem també als pares perquè el col·lisionador pot ser en un fill del model.
        Target target = other.GetComponentInParent<Target>();
        if (target != null)
            target.TakeDamage(damage);

        Destroy(gameObject);
    }
}
