using UnityEngine;

// Omple els dos costats d'un tros del raïl amb edificis de mides diferents.
// Els edificis es creen en començar la partida, seguint el raïl, de manera que
// també queden ben posats a les corbes.
//
// Fem servir una llavor (seed) fixa per als nombres aleatoris: així la ciutat
// surt sempre igual a cada partida, com un nivell dissenyat, però no cal
// col·locar els edificis un per un.
public class BuildingRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject buildingPrefab;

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

        GameObject building = Instantiate(buildingPrefab, position, railRotation, transform);

        // El prefab té la base a la seva posició, així en escalar-lo només creix cap amunt.
        float width = Random.Range(minWidth, maxWidth);
        float height = Random.Range(minHeight, maxHeight);
        float depth = Random.Range(minWidth, maxWidth);
        building.transform.localScale = new Vector3(width, height, depth);
    }
}
