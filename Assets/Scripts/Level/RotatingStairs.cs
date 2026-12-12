using System.Collections;
using UnityEngine;

// Escala màgica que gira sobre la seva base: s'espera, gira, s'espera i torna.
// Va a l'objecte buit que fa d'eix (Pivot), i l'escala i la seva hitbox en són filles,
// així giren amb ell mentre la base es queda quieta.
// El mal per xoc el fa el component DamageOnContact.
public class RotatingStairs : MonoBehaviour
{
    public float turnAngle = 90f;   // graus que gira, en negatiu ho fa cap a l'altre costat
    public float turnTime = 1.5f;   // segons que triga a girar
    public float waitTime = 1f;     // segons que s'espera quieta a cada extrem

    void Start()
    {
        StartCoroutine(MoveStairs());
    }

    // Repeteix el moviment mentre existeixi l'escala.
    IEnumerator MoveStairs()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitTime);
            yield return StartCoroutine(Turn(0f, turnAngle));
            yield return new WaitForSeconds(waitTime);
            yield return StartCoroutine(Turn(turnAngle, 0f));
        }
    }

    // Gira de l'angle "from" a l'angle "to" en turnTime segons.
    // SmoothStep fa que arrenqui i freni a poc a poc, perquè l'escala sembli pesada.
    IEnumerator Turn(float from, float to)
    {
        float time = 0f;
        while (time < turnTime)
        {
            time += Time.deltaTime;
            float angle = Mathf.SmoothStep(from, to, time / turnTime);

            // Rotació local, perquè funcioni igual encara que l'obstacle estigui girat en una corba.
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;   // esperem al fotograma següent
        }
    }
}
