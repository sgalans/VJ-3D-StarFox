using UnityEngine;

// Tercer orbe del boss. Vola davant del boss i cal seguir-lo amb la mira.
// Cada eix va a una velocitat diferent perquè el camí no sembli sempre igual.
public class FloatingOrb : MonoBehaviour
{
    public Vector3 center = new Vector3(0f, 8f, 9f);
    public Vector3 range = new Vector3(16f, 5f, 2f);   // metres en cada eix
    public Vector3 speed = new Vector3(0.9f, 1.7f, 1.3f);

    float time = 0f;

    void Update()
    {
        // Comptem des que apareix perquè surti sempre pel mig.
        time += Time.deltaTime;

        Vector3 position;
        position.x = center.x + range.x * Mathf.Sin(time * speed.x);
        position.y = center.y + range.y * Mathf.Sin(time * speed.y);
        position.z = center.z + range.z * Mathf.Sin(time * speed.z);
        transform.localPosition = position;
    }
}
