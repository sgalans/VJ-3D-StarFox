using UnityEngine;

// Tercer orbe del boss: és com els altres, però no està quiet. Vola per davant del boss
// d'un costat a l'altre i amunt i avall, i per destruir-lo cal anar-lo seguint amb la mira.
// El camí es repeteix, però com que cada eix va a una velocitat diferent no sembla sempre igual.
// Fa servir la posició respecte del boss, perquè vagi amb ell si es mou.
public class FloatingOrb : MonoBehaviour
{
    public Vector3 center = new Vector3(0f, 8f, 9f);   // punt al voltant del qual vola
    public Vector3 range = new Vector3(16f, 5f, 2f);   // metres que s'allunya del centre en cada eix
    public Vector3 speed = new Vector3(0.9f, 1.7f, 1.3f);   // radians per segon de cada eix

    float time = 0f;

    void Update()
    {
        // Comptem el temps des que apareix, perquè surti sempre pel mig, davant de la cara.
        time += Time.deltaTime;

        Vector3 position;
        position.x = center.x + range.x * Mathf.Sin(time * speed.x);
        position.y = center.y + range.y * Mathf.Sin(time * speed.y);
        position.z = center.z + range.z * Mathf.Sin(time * speed.z);
        transform.localPosition = position;
    }
}
