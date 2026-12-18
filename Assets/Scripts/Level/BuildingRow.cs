using UnityEngine;

// Omple els dos costats d'un tros del raïl amb edificis de mides diferents.
// Els edificis es creen en començar la partida, seguint el raïl, de manera que
// també queden ben posats a les corbes.
//
// Fem servir una llavor (seed) fixa per als nombres aleatoris: així la ciutat
// surt sempre igual a cada partida, com un nivell dissenyat, però no cal
// col·locar els edificis un per un.
//
// Si la llista "prefabs" té models, cada edifici és un d'aquests models triat a l'atzar
// (els edificis de Nova York de la ciutat). Si és buida, es fa servir el cub de
// "buildingPrefab" estirat a la mida que toca, com abans.
public class BuildingRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject buildingPrefab;    // cub que s'estira (si no hi ha models a la llista)
    public GameObject[] prefabs;         // models d'edifici entre els quals s'escull

    [Header("Models")]
    public float facadeAngle = 0f;       // graus que cal girar el model perquè la façana miri al raïl
    public int damage = 20;              // mal que fa a la nau si hi xoca
    public float minFrontDistance = 0f;  // la façana no queda mai més a prop del raïl que això (fanals, voreres...)

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // on comencen els edificis (metres de raïl)
    public float toDistance = 400f;      // on acaben
    public float spacing = 14f;          // distància entre edificis d'un mateix costat

    [Header("Forats sense edificis")]
    public float[] gaps;                 // metres de raïl on hi ha un pont o una altra cosa gran
    public float gapSize = 30f;          // metres que queden buits abans i després de cada forat

    [Header("Mides")]
    public float minSideDistance = 15f;  // distància del centre de l'edifici al raïl
    public float maxSideDistance = 30f;
    public float minWidth = 6f;
    public float maxWidth = 12f;
    public float minHeight = 8f;
    public float maxHeight = 35f;

    [Header("Altres")]
    public float groundHeight = -10f;    // alçada del terra on es recolzen
    public int seed = 1;                 // canviant-la surt una altra ciutat

    void Start()
    {
        Random.InitState(seed);

        for (float d = fromDistance; d <= toDistance; d += spacing)
        {
            if (IsInGap(d))
                continue;

            CreateBuilding(d, 1f);    // costat dret
            CreateBuilding(d, -1f);   // costat esquerre
        }
    }

    // Diu si la distància d cau a prop d'algun dels forats.
    bool IsInGap(float d)
    {
        for (int i = 0; i < gaps.Length; i++)
        {
            if (Mathf.Abs(d - gaps[i]) < gapSize)
                return true;
        }
        return false;
    }

    // Crea un edifici a la distància d del raïl, a la dreta (side = 1) o a l'esquerra (side = -1).
    void CreateBuilding(float d, float side)
    {
        Vector3 railPosition = railPath.GetPosition(d);
        Quaternion railRotation = railPath.GetRotation(d);

        // Ens apartem del raïl cap al costat, en la direcció "dreta" del raïl en aquell punt.
        float sideDistance = Random.Range(minSideDistance, maxSideDistance);
        Vector3 position = railPosition + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        if (prefabs != null && prefabs.Length > 0)
        {
            CreateModel(railPosition, railRotation, side, sideDistance);
            return;
        }

        GameObject building = Instantiate(buildingPrefab, position, railRotation, transform);

        // El prefab té la base a la seva posició, així en escalar-lo només creix cap amunt.
        float width = Random.Range(minWidth, maxWidth);
        float height = Random.Range(minHeight, maxHeight);
        float depth = Random.Range(minWidth, maxWidth);
        building.transform.localScale = new Vector3(width, height, depth);
    }

    // Crea un dels models d'edifici a sideDistance metres del raïl, amb la façana mirant al raïl.
    void CreateModel(Vector3 railPosition, Quaternion railRotation, float side, float sideDistance)
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        GameObject building = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);

        // Els models no tenen tots la mateixa mida ni el punt d'origen al mateix lloc,
        // així que en mesurem la capsa abans de girar-los i escalar-los.
        Bounds bounds = GetBounds(building);
        if (bounds.size.y <= 0f)
        {
            Destroy(building);   // un model sense malla no es pot col·locar
            return;
        }

        // Escalem igual en els tres eixos perquè el model no es deformi: l'alçada surt
        // de l'interval, però si llavors fos massa ample el fem més petit.
        float height = Random.Range(minHeight, maxHeight);
        float footprint = Mathf.Max(bounds.size.x, bounds.size.z);
        float scale = Mathf.Min(height / bounds.size.y, maxWidth / footprint);

        // Els edificis han d'estar drets encara que el raïl pugi o baixi: només fem servir
        // la direcció del raïl en horitzontal. La façana (l'eix Z del model) mira cap al raïl.
        Vector3 forward = railRotation * Vector3.forward;
        forward.y = 0f;
        Quaternion turn = Quaternion.Euler(0f, -90f * side + facadeAngle, 0f);
        Quaternion rotation = Quaternion.LookRotation(forward) * turn;

        // Mitja amplada de l'edifici en la direcció del raïl cap enfora. Si la façana quedés
        // més a prop que minFrontDistance (on hi ha els fanals), l'apartem fins allà.
        Vector3 across = Quaternion.Inverse(turn) * Vector3.right;
        float halfDepth = 0.5f * scale * (Mathf.Abs(across.x) * bounds.size.x + Mathf.Abs(across.z) * bounds.size.z);
        sideDistance = Mathf.Max(sideDistance, minFrontDistance + halfDepth);
        Vector3 position = railPosition + railRotation * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // Una sola capsa per a tot l'edifici, com el cub d'abans, perquè la nau hi xoqui.
        // Es posa abans de moure el model, quan la capsa mesurada encara coincideix amb ell.
        BoxCollider box = building.AddComponent<BoxCollider>();
        box.center = building.transform.InverseTransformPoint(bounds.center);
        box.size = building.transform.InverseTransformVector(bounds.size);
        DamageOnContact danger = building.AddComponent<DamageOnContact>();
        danger.damage = damage;

        // El centre de la base del model queda just al punt on va l'edifici.
        Vector3 baseCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        building.transform.localScale = building.transform.localScale * scale;
        building.transform.rotation = rotation;
        building.transform.position = position - rotation * (baseCenter * scale);
    }

    // Capsa que tanca tots els models d'un objecte (en coordenades del món).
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
