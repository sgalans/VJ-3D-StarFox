using System.Collections;
using UnityEngine;

// Base dels ítems: fan un bot en aparèixer, giren i van cap a la nau en recollir-los.
// Cada ítem fa el seu efecte a Apply().
public class Pickup : MonoBehaviour
{
    public float spinSpeed = 120f;
    public float jumpHeight = 4f;
    public float jumpTime = 0.4f;
    public float collectTime = 0.3f;
    public float lifetime = 10f;
    public GameObject collectEffect;

    [Header("Zona on arriba la nau")]
    public float maxX = 8f;           // una mica menys que els límits de la nau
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

    // Fa un bot on ha mort l'enemic, dins de la zona on pot arribar la nau.
    IEnumerator Jump()
    {
        Vector3 start = transform.position;
        Vector3 target = GetReachablePosition(start);

        float time = 0f;
        while (time < jumpTime)
        {
            time += Time.deltaTime;
            float t = time / jumpTime;

            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = Vector3.Lerp(start, target, t) + Vector3.up * height;
            yield return null;
        }
        transform.position = target;
    }

    // Alguns enemics moren fora de l'abast de la nau, com el mag dret.
    // Busquem el punt més proper on la nau hi pot arribar.
    Vector3 GetReachablePosition(Vector3 position)
    {
        RailMover railMover = FindAnyObjectByType<RailMover>();
        RailPath path = railMover.path;

        // Busquem el metre de rail mes proper, també funciona a les corbes.
        float nearest = railMover.GetDistance();
        for (float d = railMover.GetDistance(); d < railMover.GetDistance() + 150f; d += 1f)
        {
            if (Vector3.Distance(position, path.GetPosition(d)) < Vector3.Distance(position, path.GetPosition(nearest)))
                nearest = d;
        }

        Vector3 railPosition = path.GetPosition(nearest);
        Quaternion railRotation = path.GetRotation(nearest);
        Vector3 local = Quaternion.Inverse(railRotation) * (position - railPosition);
        local.x = Mathf.Clamp(local.x, -maxX, maxX);
        local.y = Mathf.Clamp(local.y, -maxY, maxY);
        return railPosition + railRotation * local;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || collected)
            return;

        collected = true;
        Apply(player.gameObject);

        StopAllCoroutines();
        StartCoroutine(Collect(player.transform));
    }

    protected virtual void Apply(GameObject ship)
    {
    }

    // Va cap a la nau encongint-se, perquè no desaparegui de cop.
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

        // Filles de la nau perquè avancin amb ella.
        if (ship.gameObject.activeInHierarchy)
            Instantiate(collectEffect, ship.position, ship.rotation, ship);

        Destroy(gameObject);
    }
}
