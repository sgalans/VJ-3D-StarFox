using UnityEngine;

// És una cosa provisional que simula el camí que es segueix: posa columnes a banda i banda del raïl perquè es noti que avancem
// i que girem. Quan tinguem el nivell de vritat (edificis, etc.) aquest script s'esborrarà.
public class RailMarkers : MonoBehaviour
{
    public RailPath path;
    public float spacing = 25f;       // metres entre columnes
    public float sideDistance = 20f;  // metres des del raïl fins a cada columna

    void Start()
    {
        for (float d = 0f; d < path.GetTotalLength(); d += spacing)
        {
            Vector3 position = path.GetPosition(d);
            Quaternion rotation = path.GetRotation(d);

            CreateColumn(position + rotation * Vector3.right * sideDistance, rotation);
            CreateColumn(position - rotation * Vector3.right * sideDistance, rotation);
        }
    }

    void CreateColumn(Vector3 position, Quaternion rotation)
    {
        GameObject column = GameObject.CreatePrimitive(PrimitiveType.Cube);
        column.transform.position = position;
        column.transform.rotation = rotation;
        column.transform.localScale = new Vector3(2f, 20f, 2f);
        column.transform.parent = transform;
    }
}
