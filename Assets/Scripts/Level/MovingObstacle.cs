using UnityEngine;

// Obstacle que va i ve de costat a costat (o amunt i avall).
public class MovingObstacle : MonoBehaviour
{
    public Vector3 localAxis = Vector3.right;   // en coordenades de l'obstacle
    public float distance = 8f;                 // metres a cada costat
    public float speed = 1.5f;
    public float timeOffset = 0f;               // perquè no vagin sincronitzats

    Vector3 startPosition;
    Vector3 moveDirection;

    void Start()
    {
        // Posició local, perquè si el pare es mou l'obstacle vagi amb ell.
        startPosition = transform.localPosition;

        // Girem l'eix amb l'obstacle, perquè funcioni a les corbes.
        moveDirection = transform.localRotation * localAxis.normalized;
    }

    void Update()
    {
        // El sinus frena als extrems.
        float offset = Mathf.Sin((Time.time + timeOffset) * speed) * distance;
        transform.localPosition = startPosition + moveDirection * offset;
    }
}
