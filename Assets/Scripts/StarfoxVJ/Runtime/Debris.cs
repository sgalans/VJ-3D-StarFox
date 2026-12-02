using UnityEngine;

namespace StarfoxVJ
{
    public class Debris : MonoBehaviour
    {
        public Vector3 velocity;
        float life = 1f;
        Vector3 spin;

        void Start()
        {
            spin = Random.insideUnitSphere * 720f;
        }

        void Update()
        {
            velocity += Physics.gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            transform.Rotate(spin * Time.deltaTime);
            life -= Time.deltaTime;
            transform.localScale *= 1f - Time.deltaTime * 1.2f;
            if (life <= 0f) Destroy(gameObject);
        }
    }
}
