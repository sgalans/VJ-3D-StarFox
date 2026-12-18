using UnityEngine;

// Posa edificis als dos costats d'un tros del raïl, també a les corbes.
// La seed fixa fa que la ciutat surti sempre igual.
// Si la llista prefabs és buida, es fa servir el cub de buildingPrefab estirat.
public class BuildingRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject buildingPrefab;
    public GameObject[] prefabs;

    [Header("Models")]
    public float facadeAngle = 0f;       // perquè la façana miri al raïl
    public int damage = 20;
    public float minFrontDistance = 0f;  // distància mínima de la façana al raïl

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // metres de raïl
    public float toDistance = 400f;
    public float spacing = 14f;

    [Header("Forats sense edificis")]
    public float[] gaps;                 // metres de raïl on hi ha un pont
    public float gapSize = 30f;

    [Header("Mides")]
    public float minSideDistance = 15f;
    public float maxSideDistance = 30f;
    public float minWidth = 6f;
    public float maxWidth = 12f;
    public float minHeight = 8f;
    public float maxHeight = 35f;

    [Header("Altres")]
    public float groundHeight = -10f;
    public int seed = 1;

    void Start()
    {
        Random.InitState(seed);

        for (float d = fromDistance; d <= toDistance; d += spacing)
        {
            if (IsInGap(d))
                continue;

            CreateBuilding(d, 1f);
            CreateBuilding(d, -1f);
        }
    }

    bool IsInGap(float d)
    {
        for (int i = 0; i < gaps.Length; i++)
        {
            if (Mathf.Abs(d - gaps[i]) < gapSize)
                return true;
        }
        return false;
    }

    // side = 1 dreta, side = -1 esquerra
    void CreateBuilding(float d, float side)
    {
        Vector3 railPosition = railPath.GetPosition(d);
        Quaternion railRotation = railPath.GetRotation(d);

        float sideDistance = Random.Range(minSideDistance, maxSideDistance);
        Vector3 position = railPosition + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        if (prefabs != null && prefabs.Length > 0)
        {
            CreateModel(railPosition, railRotation, side, sideDistance);
            return;
        }

        GameObject building = Instantiate(buildingPrefab, position, railRotation, transform);

        // El prefab té la base a la seva posició, així només creix cap amunt.
        float width = Random.Range(minWidth, maxWidth);
        float height = Random.Range(minHeight, maxHeight);
        float depth = Random.Range(minWidth, maxWidth);
        building.transform.localScale = new Vector3(width, height, depth);
    }

    void CreateModel(Vector3 railPosition, Quaternion railRotation, float side, float sideDistance)
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        GameObject building = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);

        // Els models tenen mides i orígens diferents, per això en mesurem la capsa.
        Bounds bounds = GetBounds(building);
        if (bounds.size.y <= 0f)
        {
            Destroy(building);
            return;
        }

        // Escala igual als tres eixos perquè no es deformi.
        float height = Random.Range(minHeight, maxHeight);
        float footprint = Mathf.Max(bounds.size.x, bounds.size.z);
        float scale = Mathf.Min(height / bounds.size.y, maxWidth / footprint);

        // Només la direcció horitzontal del raïl, perquè els edificis quedin drets.
        Vector3 forward = railRotation * Vector3.forward;
        forward.y = 0f;
        Quaternion turn = Quaternion.Euler(0f, -90f * side + facadeAngle, 0f);
        Quaternion rotation = Quaternion.LookRotation(forward) * turn;

        // Si la façana queda massa a prop del raïl, l'apartem.
        Vector3 across = Quaternion.Inverse(turn) * Vector3.right;
        float halfDepth = 0.5f * scale * (Mathf.Abs(across.x) * bounds.size.x + Mathf.Abs(across.z) * bounds.size.z);
        sideDistance = Mathf.Max(sideDistance, minFrontDistance + halfDepth);
        Vector3 position = railPosition + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // Una sola capsa per xocar-hi, posada abans de moure el model.
        BoxCollider box = building.AddComponent<BoxCollider>();
        box.center = building.transform.InverseTransformPoint(bounds.center);
        box.size = building.transform.InverseTransformVector(bounds.size);
        DamageOnContact danger = building.AddComponent<DamageOnContact>();
        danger.damage = damage;

        Vector3 baseCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        building.transform.localScale = building.transform.localScale * scale;
        building.transform.rotation = rotation;
        building.transform.position = position - rotation * (baseCenter * scale);
    }

    // Capsa que tanca tots els models d'un objecte.
    Bounds GetBounds(GameObject building)
    {
        Renderer[] renderers = building.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return new Bounds();

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }
}
