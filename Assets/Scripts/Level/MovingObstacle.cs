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
        startPosition = transform.position;

        // Passem l'eix a coordenades del món segons la rotació de l'obstacle.
        // Així, si el girem perquè quedi travessat en una corba, es mou en la direcció correcta.
        moveDirection = transform.TransformDirection(localAxis.normalized);
    }

    void Update()
    {
        // El sinus va de -1 a 1 i torna, suau als extrems: l'obstacle frena abans de girar.
        float offset = Mathf.Sin((Time.time + timeOffset) * speed) * distance;
        transform.position = startPosition + moveDirection * offset;
    }
}
