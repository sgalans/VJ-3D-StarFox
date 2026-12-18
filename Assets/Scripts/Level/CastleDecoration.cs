using UnityEngine;

// Repeteix un objecte (torxes, estendards...) a les dues parets del castell.
public class CastleDecoration : MonoBehaviour
{
    public RailPath railPath;
    public GameObject prefab;            // ha de mirar cap a la seva Z

    public float fromDistance = 0f;      // metres de raïl
    public float toDistance = 400f;
    public float spacing = 24f;
    public float sideDistance = 13.5f;   // la paret és a 14
    public float height = 0f;            // 0 alçada del raïl, -10 el terra

    void Start()
    {
        for (float d = fromDistance; d < toDistance; d += spacing)
        {
            Create(d, 1f);
            Create(d, -1f);
        }
    }

    void Create(float d, float side)
    {
        Vector3 right = railPath.GetRotation(d) * Vector3.right;

        Vector3 position = railPath.GetPosition(d) + right * side * sideDistance + Vector3.up * height;

        // El de la dreta mira cap a l'esquerra i al revés.
        Quaternion rotation = Quaternion.LookRotation(-right * side);

        Instantiate(prefab, position, rotation, transform);
    }
}
