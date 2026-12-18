using System.Collections;
using UnityEngine;

// Escala que gira sobre la seva base: espera, gira, espera i torna.
// Va a l'objecte Pivot, i l'escala i la hitbox en són filles.
public class RotatingStairs : MonoBehaviour
{
    public float turnAngle = 90f;   // en negatiu gira cap a l'altre costat
    public float turnTime = 1.5f;
    public float waitTime = 1f;

    void Start()
    {
        StartCoroutine(MoveStairs());
    }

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

    // SmoothStep fa que arrenqui i freni a poc a poc.
    IEnumerator Turn(float from, float to)
    {
        float time = 0f;
        while (time < turnTime)
        {
            time += Time.deltaTime;
            float angle = Mathf.SmoothStep(from, to, time / turnTime);

            // Rotació local, perquè funcioni també a les corbes.
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }
    }
}
