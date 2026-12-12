using UnityEngine;

// Omple els dos costats d'un tros del raïl amb arbres (o roques), igual que
// BuildingRow ho fa amb els edificis. La diferència és que aquí tenim diversos
// models i n'escollim un a l'atzar cada vegada, perquè el bosc no es vegi repetit.
public class TreeRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject[] prefabs;         // models entre els quals s'escull

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // on comencen (metres de raïl)
    public float toDistance = 400f;      // on acaben
    public float spacing = 8f;           // distància entre arbres d'un mateix costat

    [Header("Forats sense arbres")]
    public float[] gaps;                 // metres de raïl on hi ha un pont
    public float gapSize = 30f;          // metres que queden buits abans i després de cada forat

    [Header("Mides")]
    public float minSideDistance = 17f;  // distància al raïl, prou lluny perquè la nau no hi arribi
    public float maxSideDistance = 50f;
    public float minScale = 2f;
    public float maxScale = 3f;

    [Header("Altres")]
    public float groundHeight = -10f;    // alçada del terra
    public int seed = 1;                 // canviant-la surt un altre bosc

    void Start()
    {
        // Amb una llavor fixa el bosc surt igual a cada partida.
        Random.InitState(seed);

        for (float d = fromDistance; d <= toDistance; d += spacing)
        {
            if (IsInGap(d))
                continue;

            CreateTree(d, 1f);    // costat dret
            CreateTree(d, -1f);   // costat esquerre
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

    // Crea un arbre a la distància d del raïl, a la dreta (side = 1) o a l'esquerra (side = -1).
    void CreateTree(float d, float side)
    {
        float sideDistance = Random.Range(minSideDistance, maxSideDistance);
        Vector3 position = railPath.GetPosition(d) + railPath.GetRotation(d) * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // Cada arbre mira cap a un costat diferent, així el mateix model no sembla sempre igual.
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        GameObject tree = Instantiate(prefab, position, rotation, transform);
        tree.transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
    }
}
