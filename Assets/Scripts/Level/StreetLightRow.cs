using UnityEngine;

// Falans a les dues voreres de la cituat, amb el braç cap a la carretera.
public class StreetLightRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject prefab;            // amb el braç cap a -X

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // metres de raïl
    public float toDistance = 1565f;
    public float spacing = 30f;

    [Header("Posició")]
    public float sideDistance = 10.5f;
    public float groundHeight = -9.83f;
    public float scale = 2.5f;

    [Header("Xoc")]
    public int damage = 10;              // 0 no fa mal
    public float postWidth = 0.4f;

    void Start()
    {
        if (railPath == null)
            railPath = FindAnyObjectByType<RailPath>();
        if (railPath == null || prefab == null)
            return;

        float end = Mathf.Min(toDistance, railPath.GetTotalLength());
        for (float d = fromDistance; d <= end; d += spacing)
        {
            CreateLight(d, 1f);
            CreateLight(d, -1f);
        }
    }

    // side = 1 dreta, side = -1 esquerra
    void CreateLight(float d, float side)
    {
        Quaternion railRotation = railPath.GetRotation(d);
        Vector3 position = railPath.GetPosition(d) + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // A l'esquerra el girem mitja volta perquè el braç miri a la carretera.
        Vector3 forward = railRotation * Vector3.forward;
        forward.y = 0f;
        Quaternion rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, side > 0f ? 0f : 180f, 0f);

        GameObject streetLight = Instantiate(prefab, position, rotation, transform);
        streetLight.transform.localScale = Vector3.one * scale;

        // Treiem les llums de veritat perquè amb tants fanals costarien massa.
        foreach (Light lamp in streetLight.GetComponentsInChildren<Light>())
            Destroy(lamp);

        // Només el pal fa mal.
        if (damage > 0)
        {
            Bounds bounds = GetBounds(streetLight);
            float height = bounds.max.y - position.y;
            BoxCollider box = streetLight.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, height / 2f, 0f) / scale;
            box.size = new Vector3(postWidth, height, postWidth) / scale;
            streetLight.AddComponent<DamageOnContact>().damage = damage;
        }
    }

    Bounds GetBounds(GameObject target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return new Bounds(target.transform.position, Vector3.one);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }
}
