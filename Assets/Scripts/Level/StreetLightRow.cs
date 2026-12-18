using UnityEngine;

// Fanals a les dues voreres de la carretera de la ciutat, un cada spacing metres de raïl,
// amb el braç cap a la carretera. Es creen en començar la partida, com els edificis
// de BuildingRow, i així també segueixen les corbes.
public class StreetLightRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject prefab;            // el fanal, amb el braç cap a l'eix X negatiu del model

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // on comencen (metres de raïl)
    public float toDistance = 1565f;     // on acaben
    public float spacing = 30f;          // distància entre fanals d'un mateix costat

    [Header("Posició")]
    public float sideDistance = 10.5f;   // distància al raïl, sobre la vorera
    public float groundHeight = -9.83f;  // alçada de la vorera (la de RoadStrip)
    public float scale = 2.5f;           // els models fan uns 3 m; així fan uns 7 m

    [Header("Xoc")]
    public int damage = 10;              // mal si la nau toca el pal (0 = no fa res)
    public float postWidth = 0.4f;       // gruix de la capsa del pal

    void Start()
    {
        if (railPath == null)
            railPath = FindAnyObjectByType<RailPath>();
        if (railPath == null || prefab == null)
            return;

        float end = Mathf.Min(toDistance, railPath.GetTotalLength());
        for (float d = fromDistance; d <= end; d += spacing)
        {
            CreateLight(d, 1f);    // costat dret
            CreateLight(d, -1f);   // costat esquerre
        }
    }

    // Crea un fanal a la distància d del raïl, a la dreta (side = 1) o a l'esquerra (side = -1).
    void CreateLight(float d, float side)
    {
        Quaternion railRotation = railPath.GetRotation(d);
        Vector3 position = railPath.GetPosition(d) + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // El braç del model va cap a -X. A la dreta del raïl ja mira cap a la carretera,
        // i a l'esquerra el girem mitja volta.
        Vector3 forward = railRotation * Vector3.forward;
        forward.y = 0f;
        Quaternion rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, side > 0f ? 0f : 180f, 0f);

        GameObject streetLight = Instantiate(prefab, position, rotation, transform);
        streetLight.transform.localScale = Vector3.one * scale;

        // Els models porten llums de veritat (Spot Light), però amb un centenar de fanals
        // costarien massa. Ens quedem només amb el vidre que brilla.
        foreach (Light lamp in streetLight.GetComponentsInChildren<Light>())
            Destroy(lamp);

        // Només el pal fa mal: el braç queda per sobre de la carretera i seria injust.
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

    // Capsa que tanca tots els models d'un objecte (en coordenades del món).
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
