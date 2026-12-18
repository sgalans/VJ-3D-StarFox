using UnityEngine;

// Pont del boss i illes flotants. Durant el combat la nau està quieta i el pont
// es mou cap a ella. Les peces que queden darrere tornen al fons.
public class EndlessBridge : MonoBehaviour
{
    public RailPath railPath;
    public RailMover railMover;
    public float startDistance = 5896f;  // metres de raïl
    public float behind = 50f;           // metres darrere de la nau on una peça ja no es veu

    [Header("Pont")]
    public GameObject sectionPrefab;
    public float sectionLength = 40f;    // ha de ser la llargada del prefab
    public int sectionCount = 22;

    [Header("Illes")]
    public GameObject[] islandPrefabs;
    public int islandCount = 44;
    public float minSideDistance = 45f;  // perquè no toquin el pont ni els mazos
    public float maxSideDistance = 130f;
    public float minHeight = -40f;
    public float maxHeight = 25f;
    public float minScale = 0.7f;
    public float maxScale = 1.6f;
    public int seed = 1;

    GameObject[] pieces;                 // primer el pont i després les illes
    Vector3[] startPositions;
    float length;
    float moved = 0f;

    void Start()
    {
        // Ens posem a l'inici del pont, i així la Z local de les peces són metres de pont.
        transform.position = railPath.GetPosition(startDistance);
        transform.rotation = railPath.GetRotation(startDistance);

        length = sectionLength * sectionCount;
        pieces = new GameObject[sectionCount + islandCount];
        startPositions = new Vector3[pieces.Length];

        for (int i = 0; i < sectionCount; i++)
            CreatePiece(i, sectionPrefab, new Vector3(0f, 0f, i * sectionLength));

        Random.InitState(seed);
        for (int i = 0; i < islandCount; i++)
            CreateIsland(i);
    }

    void CreatePiece(int index, GameObject prefab, Vector3 position)
    {
        pieces[index] = Instantiate(prefab, transform);
        pieces[index].transform.localPosition = position;
        startPositions[index] = position;
    }

    void CreateIsland(int i)
    {
        // Una a cada costat, repartides pel pont.
        float side = 1f;
        if (i % 2 == 1)
            side = -1f;

        Vector3 position;
        position.x = side * Random.Range(minSideDistance, maxSideDistance);
        position.y = Random.Range(minHeight, maxHeight);
        position.z = i * length / islandCount;

        int index = sectionCount + i;
        CreatePiece(index, islandPrefabs[Random.Range(0, islandPrefabs.Length)], position);

        // Gir i mida diferents perquè no semblin iguals.
        pieces[index].transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        pieces[index].transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
    }

    void Update()
    {
        // Si el jugador ha mort, deixem el pont com al principi.
        if (railMover.GetDistance() < startDistance)
        {
            if (moved > 0f)
            {
                moved = 0f;
                PlacePieces();
            }
            return;
        }

        if (railMover.moving)
            return;

        moved += railMover.speed * Time.deltaTime;
        PlacePieces();
    }

    void PlacePieces()
    {
        float limit = railMover.GetDistance() - startDistance - behind;

        for (int i = 0; i < pieces.Length; i++)
        {
            Vector3 position = startPositions[i];
            position.z -= moved;

            // Repeat fa que la peça que surt per darrere torni a entrar pel fons.
            if (position.z < limit)
                position.z = limit + Mathf.Repeat(position.z - limit, length);

            pieces[i].transform.localPosition = position;
        }
    }
}
