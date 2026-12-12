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
        for (int i = 0; i < objects.Length; i++)
            Spawn(objects[i]);
    }

    void Spawn(LevelObject levelObject)
    {
        // Mitja volta perquè miri cap al jugador, que ve en sentit contrari.
        Quaternion rotation = railPath.GetRotation(levelObject.distance) * Quaternion.Euler(0f, 180f, 0f);

        Instantiate(levelObject.prefab, GetWorldPosition(levelObject), rotation, transform);
    }

    // Punt del raïl més el desplaçament cap al costat i cap amunt. En multiplicar
    // per la rotació del raïl, "dreta" vol dir la dreta del raïl en aquell punt.
    Vector3 GetWorldPosition(LevelObject levelObject)
    {
        Vector3 offset = new Vector3(levelObject.x, levelObject.y, 0f);
        return railPath.GetPosition(levelObject.distance) + railPath.GetRotation(levelObject.distance) * offset;
    }

    // Dibuixa una bola vermella on anirà cada objecte, perquè a la vista Scene
    // es vegi el nivell sense haver de fer Play.
    void OnDrawGizmos()
    {
        if (railPath == null || objects == null)
            return;

        railPath.Build();
        Gizmos.color = Color.red;
        for (int i = 0; i < objects.Length; i++)
            Gizmos.DrawSphere(GetWorldPosition(objects[i]), 3f);
    }
}
