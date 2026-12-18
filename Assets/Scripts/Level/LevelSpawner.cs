using UnityEngine;

// Un enemic o obstacle de la llista del nivell.
[System.Serializable]
public class LevelObject
{
    public string name;        // només per reconèixer-lo a l'Inspector
    public GameObject prefab;
    public float distance;     // metres de raïl
    public float x;            // negatiu esquerra, positiu dreta
    public float y;            // 0 alçada del raïl, -10 el terra
    public float rotation;     // 0 de cara al jugador
    public GameObject item;    // ítem que deixa en morir
    public float timeOffset;   // desfasament del moviment, per als que van i venen
}

// Crea els enemics i obstacles del nivell per distància sobre el raïl.
public class LevelSpawner : MonoBehaviour
{
    public RailPath railPath;
    public LevelObject[] objects;

    void Start()
    {
        SpawnFrom(0f);
    }

    // Esborra el nivell i el torna a crear a partir d'una distància.
    // El fa servir el GameManager en reaparèixer. El que queda darrere no es crea.
    public void SpawnFrom(float distance)
    {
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

        Target target = created.GetComponent<Target>();
        if (target != null)
            target.item = levelObject.item;

        // Si va i ve, li sumem el desfasament a totes les peces que es mouen.
        MovingObstacle[] moving = created.GetComponentsInChildren<MovingObstacle>();
        for (int i = 0; i < moving.Length; i++)
            moving[i].timeOffset += levelObject.timeOffset;
    }

    // Mitja volta perquè miri cap al jugador, més la rotació de la llista.
    Quaternion GetWorldRotation(LevelObject levelObject)
    {
        return railPath.GetRotation(levelObject.distance) * Quaternion.Euler(0f, 180f + levelObject.rotation, 0f);
    }

    // Punt del raïl més el desplaçament cap al costat i cap amunt.
    Vector3 GetWorldPosition(LevelObject levelObject)
    {
        Vector3 offset = new Vector3(levelObject.x, levelObject.y, 0f);
        return railPath.GetPosition(levelObject.distance) + railPath.GetRotation(levelObject.distance) * offset;
    }

    // Dibuixa el nivell a la vista Scene sense haver de fer Play.
    void OnDrawGizmos()
    {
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

        Matrix4x4 place = Matrix4x4.TRS(position, GetWorldRotation(levelObject), root.localScale);

        // Dibuixem cada peça del prefab al seu lloc.
        Gizmos.color = Color.red;
        MeshFilter[] pieces = levelObject.prefab.GetComponentsInChildren<MeshFilter>();
        for (int i = 0; i < pieces.Length; i++)
        {
            Gizmos.matrix = place * root.worldToLocalMatrix * pieces[i].transform.localToWorldMatrix;
            Gizmos.DrawMesh(pieces[i].sharedMesh);
        }
        Gizmos.matrix = Matrix4x4.identity;

        // Handles només existeix a l'editor.
#if UNITY_EDITOR
        string label = levelObject.name + " (" + levelObject.distance + " m)";
        UnityEditor.Handles.Label(position + Vector3.up * 5f, label);
#endif
    }
}
