using UnityEngine;

// Fa avançar aquest objecte pel raïl a velocitat constant.
// La nau i la càmera en són filles, i així segueixen el raïl també a les corbes.
// Multipliquem per Time.deltaTime perquè la velocitat no depengui dels FPS.
public class RailMover : MonoBehaviour
{
    public RailPath path;
    public float speed = 25f;     // metres per segon
    public bool moving = true;
    public float startDistance = 0f;   // per provar un tros del nivell, al joc final 0

    // Amb Play again o Main menu es comença des de 0 encara que startDistance no ho sigui.
    // És static perquè no es perdi en recarregar l'escena.
    public static bool restartFromBeginning = false;

    float distance = 0f;          // metres recorreguts

    void Start()
    {
        if (restartFromBeginning)
            distance = 0f;
        else
            distance = startDistance;

        restartFromBeginning = false;
        ApplyPosition();
    }

    void Update()
    {
        if (!moving)
            return;

        distance = distance + speed * Time.deltaTime;

        if (distance >= path.GetTotalLength())
        {
            distance = path.GetTotalLength();
            moving = false;
        }
        ApplyPosition();
    }

    // Per als checkpoints i les tecles 0-3.
    public void SetDistance(float newDistance)
    {
        distance = newDistance;
        ApplyPosition();
    }

    public float GetDistance()
    {
        return distance;
    }

    void ApplyPosition()
    {
        transform.position = path.GetPosition(distance);
        transform.rotation = path.GetRotation(distance);
    }
}
