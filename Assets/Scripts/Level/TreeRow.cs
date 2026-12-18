using UnityEngine;

// Com BuildingRow però amb arbres i roques, triant un model a l'atzar.
public class TreeRow : MonoBehaviour
{
    public RailPath railPath;
    public GameObject[] prefabs;

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // metres de raïl
    public float toDistance = 400f;
    public float spacing = 8f;

    [Header("Forats sense arbres")]
    public float[] gaps;                 // metres de raïl on hi ha un pont
    public float gapSize = 30f;

    [Header("Mides")]
    public float minSideDistance = 17f;  // prou lluny perquè la nau no hi arribi
    public float maxSideDistance = 50f;
    public float minScale = 2f;
    public float maxScale = 3f;

    [Header("Altres")]
    public float groundHeight = -10f;
    public int seed = 1;

    void Start()
    {
        // Amb una seed fixa el bosc surt sempre igual.
        Random.InitState(seed);

        for (float d = fromDistance; d <= toDistance; d += spacing)
        {
            if (IsInGap(d))
                continue;

            CreateTree(d, 1f);
            CreateTree(d, -1f);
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
    void CreateTree(float d, float side)
    {
        float sideDistance = Random.Range(minSideDistance, maxSideDistance);
        Vector3 position = railPath.GetPosition(d) + railPath.GetRotation(d) * Vector3.right * side * sideDistance;
        position.y = groundHeight;

        // Gir a l'atzar perquè no semblin iguals.
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        GameObject tree = Instantiate(prefab, position, rotation, transform);
        tree.transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
    }
}
