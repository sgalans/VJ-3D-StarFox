using UnityEngine;

// Una bomba: vola recte cap al punt apuntat i explota quan toca alguna cosa o quan
// hi arriba. En explotar fa mal a tots els objectes amb vida que hi ha a prop.
public class Bomb : MonoBehaviour
{
    public float speed = 60f;          // metres per segon, més lenta que el làser
    public float explosionRadius = 15f;
    public int damage = 10;
    public GameObject explosionEffect;   // ocupa el mateix radi que explosionRadius

    // Distància que pot recórrer abans d'explotar sola. La posa PlayerShooting en
    // disparar, igual a la distància fins al punt apuntat.
    public float maxDistance = 60f;

    float travelled = 0f;   // metres recorreguts fins ara

    void Update()
    {
        float step = speed * Time.deltaTime;

        // Igual que el làser: un raig per no travessar res entre fotograma i fotograma, ignorant els triggers.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            transform.position = hit.point;
            Explode();
            return;
        }

        transform.position += transform.forward * step;
        travelled += step;
    
        // Si ha arribat al punt apuntat sense tocar res, explota igualment.
        if (travelled >= maxDistance)
            Explode();
    }

    void Explode()
    {
        // Busquem tots els col·lisionadors dins d'una esfera al voltant de la bomba.
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        for (int i = 0; i < colliders.Length; i++)
        {
            Target target = colliders[i].GetComponentInParent<Target>();
            if (target != null)
                target.TakeDamage(damage);
        }

        // Més endavant aquí hi posarem l'explosió (partícules).
        AudioManager.Play(Sfx.BombExplosion);
        Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    // Dibuixa a la vista Scene l'esfera on farà mal, per poder ajustar el radi.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
