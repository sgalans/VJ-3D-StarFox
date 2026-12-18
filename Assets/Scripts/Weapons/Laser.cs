using UnityEngine;

// Làser: avança recte i, si toca alguna cosa, li fa mal i desapareix.
// Va tan ràpid que podria travessar objectes prims, per això a cada fotograma
// llancem un raig que cobreix el tros recorregut.
public class Laser : MonoBehaviour
{
    public float speed = 150f;
    public float lifetime = 2f;    // si no toca res
    public int damage = 1;

    [Header("Espurnes")]
    public GameObject hitEffect;       // si es pot destruir
    public GameObject blockedEffect;   // si no

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float step = speed * Time.deltaTime;

        // Ignorem els triggers perquè no són coses sòlides.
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
        // El col·lisionador pot ser en un fill del model, per això busquem als pares.
        Target target = hit.collider.GetComponentInParent<Target>();

        // El color de les espurnes diu si val la pena continuar disparant.
        GameObject effect = blockedEffect;
        if (target != null)
        {
            target.TakeDamage(damage);
            effect = hitEffect;
        }

        Instantiate(effect, hit.point, Quaternion.LookRotation(hit.normal));

        Destroy(gameObject);
    }
}
