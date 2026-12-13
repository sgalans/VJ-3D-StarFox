using UnityEngine;

// Obstacle que va i ve: es desplaça de costat a costat (o amunt i avall) al voltant
// de la seva posició inicial. El jugador ha d'esperar que s'aparti per passar.
// El mal per xoc el fa el component DamageOnContact.
public class MovingObstacle : MonoBehaviour
{
    public Vector3 localAxis = Vector3.right;   // eix de moviment, en coordenades de l'obstacle
    public float distance = 8f;                 // metres que es desplaça a cada costat
    public float speed = 1.5f;                  // com més gran, més ràpid va i ve
    public float timeOffset = 0f;               // desfasament, perquè diversos obstacles no vagin sincronitzats

    Vector3 startPosition;
    Vector3 moveDirection;

    void Start()
    {
        // Fem servir la posició respecte del pare i no la del món. Així, si el pare es mou
        // (com el boss amb els orbes), l'obstacle va amb ell i no es queda enrere.
        startPosition = transform.localPosition;

        // Girem l'eix segons la rotació de l'obstacle. Així, si el posem travessat
        // en una corba, es mou en la direcció correcta.
        moveDirection = transform.localRotation * localAxis.normalized;
    }

    void Update()
    {
        // El sinus va de -1 a 1 i torna, suau als extrems: l'obstacle frena abans de girar.
        float offset = Mathf.Sin((Time.time + timeOffset) * speed) * distance;
        transform.localPosition = startPosition + moveDirection * offset;
    }
}
