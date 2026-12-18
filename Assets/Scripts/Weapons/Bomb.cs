using UnityEngine;

// Bomba: vola cap al punt apuntat i explota en tocar alguna cosa o en arribar-hi.
// Fa mal a tot el que té vida a prop.
public class Bomb : MonoBehaviour
{
    public float speed = 60f;          // més lenta que el làser
    public float explosionRadius = 15f;
    public int damage = 10;
    public GameObject explosionEffect;

    // La posa PlayerShooting, és la distància fins al punt apuntat.
    public float maxDistance = 60f;

    float travelled = 0f;

    void Update()
    {
        float step = speed * Time.deltaTime;

        // Com el làser, un raig per no travessar res.
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            transform.position = hit.point;
            Explode();
            return;
        }

        transform.position += transform.forward * step;
        travelled += step;
    
        if (travelled >= maxDistance)
            Explode();
    }

    void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        for (int i = 0; i < colliders.Length; i++)
        {
            Target target = colliders[i].GetComponentInParent<Target>();
            if (target != null)
                target.TakeDamage(damage);
        }

        AudioManager.Play(Sfx.BombExplosion);
        Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    // Dibuixa el radi a la vista Scene.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
