using UnityEngine;

// Obstacle que gira sense parar, com unes aspes que travessen el pas.
// El jugador ha de trobar el moment per passar entre els braços.
// El mal per xoc el fa el component DamageOnContact.
public class RotatingObstacle : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 0f, 45f);   // graus per segon en cada eix local

    void Update()
    {
        // Rotate gira l'objecte respecte als seus propis eixos.
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
