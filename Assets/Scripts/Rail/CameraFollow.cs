using UnityEngine;

// La càmera és filla del RailAnchor, així que ja avança i gira amb el raïl.
// Aquest script només la desplaça una mica cap on és la nau, perquè la nau no
// surti de la pantalla quan va als límits del rectangle.
public class CameraFollow : MonoBehaviour
{
    public Transform ship;
    public float followAmount = 0.5f;   // 0 = càmera quieta, 1 = segueix la nau del tot
    public float smooth = 5f;           // com més gran, més ràpid arriba a la posició

    Vector3 basePosition;   // posició local de la càmera quan la nau és al centre

    void Start()
    {
        // Agafem com a base la posició que hem posat a l'Inspector.
        basePosition = transform.localPosition;
    }

    // LateUpdate s'executa després de tots els Update, així la nau ja s'ha mogut
    // en aquest fotograma i la càmera no va un fotograma tard.
    void LateUpdate()
    {
        Vector3 shipOffset = ship.localPosition;
        Vector3 target = basePosition + new Vector3(shipOffset.x * followAmount, shipOffset.y * followAmount, 0f);

        transform.localPosition = Vector3.Lerp(transform.localPosition, target, smooth * Time.deltaTime);
    }
}
