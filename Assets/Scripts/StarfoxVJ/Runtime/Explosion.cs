using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Placeholder explosion: a flash sphere that grows and shrinks, plus flying debris cubes.
    /// Step 3 (polish) replaces this with particle systems.
    /// </summary>
    public class Explosion : MonoBehaviour
    {
        float size;
        float t;
        const float Duration = 0.45f;

        public static void Spawn(Vector3 position, float size, Color color, int debris = 6)
        {
            var go = GameAssets.Primitive(PrimitiveType.Sphere, "Explosion", color, GameManager.DynamicRoot, Vector3.zero, Vector3.one * 0.1f);
            go.transform.position = position;
            var e = go.AddComponent<Explosion>();
            e.size = size;

            for (int i = 0; i < debris; i++)
            {
                var d = GameAssets.Primitive(PrimitiveType.Cube, "Debris", i % 2 == 0 ? color : new Color(0.25f, 0.25f, 0.25f),
                    GameManager.DynamicRoot, Vector3.zero, Vector3.one * Mathf.Max(0.15f, size * 0.12f));
                d.transform.position = position;
                d.transform.rotation = Random.rotation;
                var deb = d.AddComponent<Debris>();
                deb.velocity = Random.onUnitSphere * Random.Range(4f, 10f) * Mathf.Max(1f, size * 0.4f);
            }
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = t / Duration;
            if (k >= 1f) { Destroy(gameObject); return; }
            // Quick grow then shrink.
            float s = k < 0.3f ? Mathf.Lerp(0.1f, size, k / 0.3f) : Mathf.Lerp(size, 0f, (k - 0.3f) / 0.7f);
            transform.localScale = Vector3.one * s;
        }
    }
}
