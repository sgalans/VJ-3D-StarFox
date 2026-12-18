using UnityEngine;

// La càmera és filla del RailAnchor. Aquest script la mou una mica cap a la nau
// perquè no surti de la pantalla als límits.
public class CameraFollow : MonoBehaviour
{
    public Transform ship;
    public float followAmount = 0.5f;   // 0 quieta, 1 segueix la nau del tot
    public float smooth = 5f;

    Vector3 basePosition;

    void Start()
    {
        basePosition = transform.localPosition;
    }

    // LateUpdate perquè la nau ja s'hagi mogut en aquest fotograma.
    void LateUpdate()
    {
        Vector3 shipOffset = ship.localPosition;
        Vector3 target = basePosition + new Vector3(shipOffset.x * followAmount, shipOffset.y * followAmount, 0f);

        transform.localPosition = Vector3.Lerp(transform.localPosition, target, smooth * Time.deltaTime);
    }
}
