using System.Collections.Generic;
using UnityEngine;

namespace StarfoxVJ
{
    /// <summary>
    /// Shared asset references (filled in by <see cref="Bootstrap"/> from the scene) and helpers
    /// that build placeholder geometry. When the real models/textures arrive, assign them on the
    /// Bootstrap object or replace the primitive builders here.
    /// </summary>
    public static class GameAssets
    {
        public static Material BaseMaterial;
        public static Material Skybox;
        public static AudioClip Music;
        public static GameObject ShipModel;
        public static float ShipModelYaw;
        public static GameObject[] AsteroidPrefabs = new GameObject[0];

        static readonly Dictionary<Color, Material> materialCache = new Dictionary<Color, Material>();

        /// <summary>A lit material of the given colour (cached).</summary>
        public static Material Mat(Color color)
        {
            if (materialCache.TryGetValue(color, out var cached) && cached != null) return cached;

            Material m;
            if (BaseMaterial != null)
            {
                // Copying an existing URP material guarantees its shader is included in builds.
                m = new Material(BaseMaterial);
            }
            else
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                m = new Material(shader);
            }
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", null);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", null);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            m.name = "Generated_" + ColorUtility.ToHtmlStringRGB(color);
            materialCache[color] = m;
            return m;
        }

        /// <summary>Creates a coloured primitive. The collider is removed unless <paramref name="keepCollider"/> is true.</summary>
        public static GameObject Primitive(PrimitiveType type, string name, Color color, Transform parent,
            Vector3 localPosition, Vector3 localScale, bool keepCollider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (!keepCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            go.GetComponent<Renderer>().sharedMaterial = Mat(color);
            return go;
        }

        /// <summary>
        /// Instantiates the ship model, centred and scaled to <paramref name="length"/> metres,
        /// or a primitive placeholder ship if no model is assigned.
        /// </summary>
        public static GameObject CreateShipVisual(Transform parent, float length)
        {
            var holder = new GameObject("ShipVisual");
            holder.transform.SetParent(parent, false);

            if (ShipModel != null)
            {
                var model = Object.Instantiate(ShipModel, holder.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.Euler(0f, ShipModelYaw, 0f);
                StripToVisuals(model);
                FitToSize(model.transform, holder.transform, length);
                return holder;
            }

            // Placeholder: body, cockpit and two swept wings.
            Primitive(PrimitiveType.Cube, "Body", new Color(0.85f, 0.85f, 0.9f), holder.transform, Vector3.zero, new Vector3(0.6f, 0.4f, 2.4f));
            Primitive(PrimitiveType.Sphere, "Cockpit", new Color(0.2f, 0.5f, 1f), holder.transform, new Vector3(0f, 0.25f, 0.3f), new Vector3(0.4f, 0.3f, 0.7f));
            var lw = Primitive(PrimitiveType.Cube, "WingL", new Color(0.2f, 0.35f, 0.9f), holder.transform, new Vector3(-0.9f, -0.05f, -0.3f), new Vector3(1.4f, 0.08f, 0.9f));
            lw.transform.localRotation = Quaternion.Euler(0f, 20f, 8f);
            var rw = Primitive(PrimitiveType.Cube, "WingR", new Color(0.2f, 0.35f, 0.9f), holder.transform, new Vector3(0.9f, -0.05f, -0.3f), new Vector3(1.4f, 0.08f, 0.9f));
            rw.transform.localRotation = Quaternion.Euler(0f, -20f, -8f);
            Primitive(PrimitiveType.Cube, "Fin", new Color(0.85f, 0.2f, 0.2f), holder.transform, new Vector3(0f, 0.35f, -0.9f), new Vector3(0.08f, 0.5f, 0.6f));
            return holder;
        }

        /// <summary>Removes colliders, rigidbodies and scripts so a prefab/model is only a visual.</summary>
        public static void StripToVisuals(GameObject go)
        {
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true)) Object.Destroy(mb);
            foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true)) Object.Destroy(rb);
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
        }

        /// <summary>Scales <paramref name="model"/> so its largest horizontal size is <paramref name="size"/> and centres it on <paramref name="holder"/>.</summary>
        public static void FitToSize(Transform model, Transform holder, float size)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            float current = Mathf.Max(b.size.x, b.size.z);
            if (current < 1e-4f) return;
            float factor = size / current;
            model.localScale *= factor;
            // Recentre: bounds were measured in world space before scaling.
            Vector3 centerLocal = holder.InverseTransformPoint(b.center);
            model.localPosition -= centerLocal * factor;
        }
    }
}
