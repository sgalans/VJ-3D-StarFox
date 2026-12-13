using UnityEngine;

// Fa avançar aquest objecte (l'"anchor" del raïl) per un RailPath a velocitat constant.
// La nau i la càmera en seran fills: així segueixen el raïl, també a les corbes,
// i la nau només s'ha de moure en X/Y locals.
//
// A cada fotograma: distància = distància + velocitat · Δt.
// Multiplicar per Time.deltaTime fa que la velocitat no depengui dels FPS.
public class RailMover : MonoBehaviour
{
    public RailPath path;
    public float speed = 25f;     // metres per segon
    public bool moving = true;
    public float startDistance = 0f;   // metres on comença la nau, per provar un tros del nivell (al joc final, 0)

    // El GameManager la posa a true abans de recarregar l'escena amb "Play again",
    // perquè la partida nova comenci a l'inici encara que estiguem provant amb un
    // startDistance diferent de 0. És static perquè sobreviu a la recàrrega de l'escena.
    public static bool restartFromBeginning = false;

    float distance = 0f;          // metres recorreguts sobre el raïl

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

        // En arribar al final del raïl, ens aturem.
        if (distance >= path.GetTotalLength())
        {
            distance = path.GetTotalLength();
            moving = false;
        }
        ApplyPosition();
    }

    // Per als checkpoints i les tecles de depuració: saltar a un punt del raïl.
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
