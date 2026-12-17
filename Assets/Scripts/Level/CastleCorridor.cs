using UnityEngine;

// Construeix un tros de passadís del castell: parets, columnes, bigues, terra i sostre.
// Com els edificis i els arbres, es crea en començar la partida seguint el raïl, i
// així també queda ben posat a les corbes.
//
// El passadís està fet de seccions rectes i curtes. A les corbes, cada secció gira
// una mica respecte de l'anterior, i les columnes tapen les unions.
public class CastleCorridor : MonoBehaviour
{
    public RailPath railPath;

    [Header("Peces")]
    public GameObject wallPrefab;        // fa 1 x 1 m, l'escalem a la mida que cal
    public GameObject pillarPrefab;      // també fa 1 m d'alt i 1 d'ample
    public GameObject floorPrefab;       // cub amb la textura de les rajoles
    public GameObject blockPrefab;       // cub de pedra per al sostre i les bigues

    [Header("Tros del raïl")]
    public float fromDistance = 0f;      // on comença (metres de raïl)
    public float toDistance = 400f;      // on acaba
    public float sectionLength = 12f;    // llargada de cada secció

    [Header("Mides")]
    public float halfWidth = 14f;        // del raïl a la paret, la nau arriba fins a 10
    public float wallHeight = 12f;       // alçada d'una filera de parets
    public int wallRows = 2;             // fileres, una a sobre de l'altra
    public float pillarWidth = 3f;
    public int pillarEvery = 2;          // seccions entre una columna i la següent
    public float groundHeight = -10f;

    void Start()
    {
        int sections = Mathf.RoundToInt((toDistance - fromDistance) / sectionLength);

        for (int i = 0; i < sections; i++)
        {
            float d = fromDistance + i * sectionLength;

            CreateWall(d, 1f);    // paret dreta
            CreateWall(d, -1f);   // paret esquerra
            CreateFloorAndCeiling(d, i);

            if (i % pillarEvery == 0)
                CreatePillars(d);
        }
    }

    float CeilingHeight()
    {
        return groundHeight + wallHeight * wallRows;
    }

    // Punt al peu de la paret, a la dreta (side = 1) o a l'esquerra (side = -1) del raïl.
    Vector3 GetWallPoint(float d, float side)
    {
        Vector3 point = railPath.GetPosition(d) + railPath.GetRotation(d) * Vector3.right * side * halfWidth;
        point.y = groundHeight;
        return point;
    }

    // La paret va d'un punt al següent. A les corbes, la de fora ha de ser més llarga
    // que la de dins, i mesurant la distància entre els dos punts no queden forats.
    void CreateWall(float d, float side)
    {
        Vector3 start = GetWallPoint(d, side);
        Vector3 end = GetWallPoint(d + sectionLength, side);
        Vector3 along = end - start;

        // El producte vectorial dona la perpendicular a la paret, que apunta cap al raïl.
        Vector3 inward = Vector3.Cross(along, Vector3.up) * side;
        Quaternion rotation = Quaternion.LookRotation(inward);

        for (int row = 0; row < wallRows; row++)
        {
            Vector3 position = (start + end) / 2f + Vector3.up * row * wallHeight;
            GameObject wall = Instantiate(wallPrefab, position, rotation, transform);
            wall.transform.localScale = new Vector3(along.magnitude, wallHeight, wallHeight);
        }
    }

    void CreateFloorAndCeiling(float d, int index)
    {
        // Una mica més llargs que la secció, perquè a les corbes no quedin forats a la
        // banda de fora. Com que se superposen, els alternem 2 cm d'alçada, si no
        // les dues superfícies parpellejarien.
        float offset = (index % 2) * 0.02f;
        Vector3 size = new Vector3(halfWidth * 2f + 2f, 0.5f, sectionLength * 1.2f);

        CreateBlock(floorPrefab, d + sectionLength / 2f, groundHeight - 0.1f - offset, size);
        CreateBlock(blockPrefab, d + sectionLength / 2f, CeilingHeight() + 0.25f + offset, size);
    }

    // Una columna a cada costat i una biga que les uneix per dalt.
    void CreatePillars(float d)
    {
        float height = wallHeight * wallRows;
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject pillar = Instantiate(pillarPrefab, GetWallPoint(d, side), railPath.GetRotation(d), transform);
            pillar.transform.localScale = new Vector3(pillarWidth, height, pillarWidth);
        }

        CreateBlock(blockPrefab, d, CeilingHeight() - 0.75f, new Vector3(halfWidth * 2f, 1.5f, pillarWidth * 0.7f));
    }

    // Crea un bloc centrat sobre el raïl, a l'alçada que li diem.
    void CreateBlock(GameObject prefab, float d, float y, Vector3 size)
    {
        Vector3 position = railPath.GetPosition(d);
        position.y = y;
        GameObject block = Instantiate(prefab, position, railPath.GetRotation(d), transform);
        block.transform.localScale = size;
    }
}
