using UnityEngine;

// Pont de la recta final, on hi ha el combat amb el boss, i les illes que suren als costats.
// Durant el combat la nau està aturada, i el que es mou és el pont: ve cap a la nau
// a la mateixa velocitat que portava, i sembla que encara volem.
// Quan una peça queda darrere de la càmera la tornem a posar al fons, així
// amb un nombre fix de peces el pont no s'acaba mai.
public class EndlessBridge : MonoBehaviour
{
    public RailPath railPath;
    public RailMover railMover;
    public float startDistance = 5896f;  // metres de raïl on comença el pont
    public float behind = 50f;           // metres darrere de la nau on una peça ja no es veu

    [Header("Pont")]
    public GameObject sectionPrefab;     // un tros de pont, que es repeteix en fila
    public float sectionLength = 40f;    // ha de ser la llargada del prefab, si no hi haurà forats
    public int sectionCount = 22;

    [Header("Illes")]
    public GameObject[] islandPrefabs;   // models entre els quals s'escull
    public int islandCount = 44;
    public float minSideDistance = 45f;  // prou lluny perquè no toquin el pont ni els mazos
    public float maxSideDistance = 130f;
    public float minHeight = -40f;
    public float maxHeight = 25f;
    public float minScale = 0.7f;
    public float maxScale = 1.6f;
    public int seed = 1;                 // amb una llavor fixa surt igual a cada partida

    GameObject[] pieces;                 // primer els trossos de pont i després les illes
    Vector3[] startPositions;            // on comença cada peça, en coordenades d'aquest objecte
    float length;                        // llargada total del pont
    float moved = 0f;                    // metres que s'ha mogut el pont

    void Start()
    {
        // Ens posem a l'inici del pont mirant endavant. Així, per a les peces, que en
        // són filles, la Z local són els metres des de l'inici del pont.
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

    // Crea una peça i se'n guarda la posició inicial, per poder-la moure a partir d'aquí.
    void CreatePiece(int index, GameObject prefab, Vector3 position)
    {
        pieces[index] = Instantiate(prefab, transform);
        pieces[index].transform.localPosition = position;
        startPositions[index] = position;
    }

    void CreateIsland(int i)
    {
        // Les repartim al llarg del pont, una a cada costat, perquè no s'acumulin.
        float side = 1f;
        if (i % 2 == 1)
            side = -1f;

        Vector3 position;
        position.x = side * Random.Range(minSideDistance, maxSideDistance);
        position.y = Random.Range(minHeight, maxHeight);
        position.z = i * length / islandCount;

        int index = sectionCount + i;
        CreatePiece(index, islandPrefabs[Random.Range(0, islandPrefabs.Length)], position);

        // Gir i mida diferents, perquè el mateix model no sembli sempre igual.
        pieces[index].transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        pieces[index].transform.localScale = Vector3.one * Random.Range(minScale, maxScale);
    }

    void Update()
    {
        // Si el jugador ha mort i ha tornat enrere, deixem el pont com al principi.
        if (railMover.GetDistance() < startDistance)
        {
            if (moved > 0f)
            {
                moved = 0f;
                PlacePieces();
            }
            return;
        }

        // Mentre la nau avança pel raïl, el pont ha d'estar quiet.
        if (railMover.moving)
            return;

        moved += railMover.speed * Time.deltaTime;
        PlacePieces();
    }

    void PlacePieces()
    {
        // Z a partir de la qual una peça ja és darrere de la càmera.
        float limit = railMover.GetDistance() - startDistance - behind;

        for (int i = 0; i < pieces.Length; i++)
        {
            Vector3 position = startPositions[i];
            position.z -= moved;

            // Repeat és el residu de la divisió: quan la peça surt per darrere,
            // torna a entrar pel fons, tantes vegades com calgui.
            if (position.z < limit)
                position.z = limit + Mathf.Repeat(position.z - limit, length);

            pieces[i].transform.localPosition = position;
        }
    }
}
