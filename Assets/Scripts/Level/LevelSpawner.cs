using UnityEngine;

// Una cosa del nivell (enemic, obstacle...): què és i en quin punt del raïl va.
[System.Serializable]
public class LevelObject
{
    public string name;        // només per reconèixer-lo a la llista de l'Inspector
    public GameObject prefab;
    public float distance;     // metres de raïl des de l'inici del nivell
    public float x;            // cap als costats: negatiu = esquerra, positiu = dreta
    public float y;            // alçada: 0 és la del raïl i -10 és el terra
    public float rotation;     // graus de gir: 0 = de cara al jugador, com un rellotge si és positiu
    public GameObject item;    // ítem que deixa en morir (només enemics), buit si no en deixa cap
    public float timeOffset;   // segons d'avantatge del moviment (només els que van i venen), per dessincronitzar-los
}

// Crea els enemics i els obstacles del nivell a partir d'una llista.
// Els col·loquem per distància sobre el raïl perquè a les corbes seria molt
// difícil calcular a mà la posició i la rotació de cadascun.
public class LevelSpawner : MonoBehaviour
{
    public RailPath railPath;
    public LevelObject[] objects;

    void Start()
    {
        SpawnFrom(0f);
    }

    // Esborra tot el que hi ha al nivell i torna a crear els objectes que són a partir
    // d'una distància. El GameManager la crida en reaparèixer a un checkpoint, així
    // tornen els enemics que ja havíem destruït i els que han fugit es tornen a posar al lloc.
    // Els que queden darrere no els creem: no es veurien, i les naus enemigues
    // es posarien a perseguir-nos per l'esquena.
    public void SpawnFrom(float distance)
    {
        // Els objectes creats són fills d'aquest. Destroy els esborra al final del fotograma.
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i].distance >= distance)
                Spawn(objects[i]);
        }
    }

    void Spawn(LevelObject levelObject)
    {
        GameObject created = Instantiate(levelObject.prefab, GetWorldPosition(levelObject), GetWorldRotation(levelObject), transform);

        // Li diem quin ítem ha de deixar. El seu Target el crearà quan es quedi sense vida.
        Target target = created.GetComponent<Target>();
        if (target != null)
            target.item = levelObject.item;

        // Si va i ve, li sumem el seu desfasament. Un prefab pot tenir diverses peces
        // que es mouen (les llibreries dobles), i així totes conserven el que ja tenien.
        MovingObstacle[] moving = created.GetComponentsInChildren<MovingObstacle>();
        for (int i = 0; i < moving.Length; i++)
            moving[i].timeOffset += levelObject.timeOffset;
    }

    // L'orientació del raïl en aquell punt, amb mitja volta perquè l'objecte
    // miri cap al jugador, que ve en sentit contrari, més el gir que li hem posat.
    Quaternion GetWorldRotation(LevelObject levelObject)
    {
        return railPath.GetRotation(levelObject.distance) * Quaternion.Euler(0f, 180f + levelObject.rotation, 0f);
    }

    // Punt del raïl més el desplaçament cap al costat i cap amunt. En multiplicar
    // per la rotació del raïl, "dreta" vol dir la dreta del raïl en aquell punt.
    Vector3 GetWorldPosition(LevelObject levelObject)
    {
        Vector3 offset = new Vector3(levelObject.x, levelObject.y, 0f);
        return railPath.GetPosition(levelObject.distance) + railPath.GetRotation(levelObject.distance) * offset;
    }

    // Dibuixa cada objecte al seu lloc amb el nom i la distància, perquè a la
    // vista Scene es vegi el nivell sense haver de fer Play.
    void OnDrawGizmos()
    {
        // En fer Play ja hi ha els objectes de veritat, i el dibuix els taparia.
        if (Application.isPlaying || railPath == null || objects == null)
            return;

        railPath.Build();
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i].prefab != null)
                DrawObject(objects[i]);
        }
    }

    void DrawObject(LevelObject levelObject)
    {
        Vector3 position = GetWorldPosition(levelObject);
        Transform root = levelObject.prefab.transform;

        // On aniria el prefab si el creéssim ara, amb la seva escala.
        Matrix4x4 place = Matrix4x4.TRS(position, GetWorldRotation(levelObject), root.localScale);

        // Un prefab pot tenir diverses peces (un grup de barrils, per exemple).
        // Dibuixem cada peça on li toca respecte de l'objecte principal.
        Gizmos.color = Color.red;
        MeshFilter[] pieces = levelObject.prefab.GetComponentsInChildren<MeshFilter>();
        for (int i = 0; i < pieces.Length; i++)
        {
            Gizmos.matrix = place * root.worldToLocalMatrix * pieces[i].transform.localToWorldMatrix;
            Gizmos.DrawMesh(pieces[i].sharedMesh);
        }
        Gizmos.matrix = Matrix4x4.identity;

        // Handles només existeix dins de l'editor, sense l'#if la build fallaria.
#if UNITY_EDITOR
        string label = levelObject.name + " (" + levelObject.distance + " m)";
        UnityEditor.Handles.Label(position + Vector3.up * 5f, label);
#endif
    }
}
