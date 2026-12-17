using System.Collections;
using UnityEngine;

// Base de tots els objectes que es poden recollir. Aquí hi ha el que tenen en comú:
// apareixen fent un bot, giren i, quan la nau els toca, van cap a ella encongint-se.
// El que fa cada ítem en recollir-lo ho diu la seva classe, a Apply().
public class Pickup : MonoBehaviour
{
    public float spinSpeed = 120f;    // graus per segon
    public float jumpHeight = 4f;     // metres que bota en aparèixer
    public float jumpTime = 0.4f;     // segons que dura el bot
    public float collectTime = 0.3f;  // segons que triga a anar cap a la nau
    public float lifetime = 10f;      // si no es recull, s'esborra quan ja ha quedat enrere
    public GameObject collectEffect;  // espurnes en arribar a la nau, d'un color diferent per a cada ítem

    [Header("Zona on arriba la nau")]
    public float maxX = 8f;           // una mica menys que els límits de la nau (10 i 6)
    public float maxY = 4f;

    bool collected = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
        StartCoroutine(Jump());
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    // Fa un bot on ha mort l'enemic i cau al mateix lloc. Si allà la nau no hi pot
    // arribar, cau al punt més proper on sí que pot.
    IEnumerator Jump()
    {
        Vector3 start = transform.position;
        Vector3 target = GetReachablePosition(start);

        float time = 0f;
        while (time < jumpTime)
        {
            time += Time.deltaTime;
            float t = time / jumpTime;

            // El sinus de 0 a 180 graus va de 0 a 1 i torna a 0, com l'alçada d'un bot.
            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = Vector3.Lerp(start, target, t) + Vector3.up * height;
            yield return null;
        }
        transform.position = target;
    }

    // Alguns enemics moren massa avall o massa al costat, com el mag dret, que és a terra.
    // Aquí busquem el punt més proper de la zona per on es pot moure la nau.
    Vector3 GetReachablePosition(Vector3 position)
    {
        RailMover railMover = FindAnyObjectByType<RailMover>();
        RailPath path = railMover.path;

        // Busquem el metre de raïl més proper a l'ítem, mirant d'un en un els
        // pròxims 150 metres. Així també funciona si l'enemic ha mort en una corba.
        float nearest = railMover.GetDistance();
        for (float d = railMover.GetDistance(); d < railMover.GetDistance() + 150f; d += 1f)
        {
            if (Vector3.Distance(position, path.GetPosition(d)) < Vector3.Distance(position, path.GetPosition(nearest)))
                nearest = d;
        }

        // Passem la posició a coordenades d'aquell punt del raïl, la limitem i la tornem
        // a passar a coordenades del món.
        Vector3 railPosition = path.GetPosition(nearest);
        Quaternion railRotation = path.GetRotation(nearest);
        Vector3 local = Quaternion.Inverse(railRotation) * (position - railPosition);
        local.x = Mathf.Clamp(local.x, -maxX, maxX);
        local.y = Mathf.Clamp(local.y, -maxY, maxY);
        return railPosition + railRotation * local;
    }

    void OnTriggerEnter(Collider other)
    {
        // Només el pot recollir la nau del jugador, i una sola vegada.
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || collected)
            return;

        collected = true;
        Apply(player.gameObject);

        StopAllCoroutines();   // per si encara estava botant
        StartCoroutine(Collect(player.transform));
    }

    // Cada ítem posa aquí el seu efecte sobre la nau.
    protected virtual void Apply(GameObject ship)
    {
    }

    // Va cap a la nau mentre s'encongeix, perquè no desaparegui de cop.
    IEnumerator Collect(Transform ship)
    {
        Vector3 start = transform.position;
        Vector3 startScale = transform.localScale;

        float time = 0f;
        while (time < collectTime)
        {
            time += Time.deltaTime;
            float t = time / collectTime;
            transform.position = Vector3.Lerp(start, ship.position, t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        // Més endavant aquí hi posarem les partícules. El so el fa cada ítem a Apply().
        // Filles de la nau perquè avancin amb ella. Si l'acaben de destruir està desactivada,
        // i les espurnes sortirien en reaparèixer.
        if (ship.gameObject.activeInHierarchy)
            Instantiate(collectEffect, ship.position, ship.rotation, ship);

        Destroy(gameObject);
    }
}
