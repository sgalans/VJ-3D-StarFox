using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarfoxVJ
{
    /// <summary>Camera, light and fog shared by all screens.</summary>
    public static class SceneSetup
    {
        public static Camera CreateCamera(string name)
        {
            var go = new GameObject(name);
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1200f;
            cam.fieldOfView = 60f;
            cam.clearFlags = GameAssets.Skybox != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.65f, 0.9f);
            go.AddComponent<AudioListener>();
            return cam;
        }

        public static Light CreateLight()
        {
            var go = new GameObject("Sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.shadows = LightShadows.Soft;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.sun = light;
            return light;
        }

        public static void ConfigureFog(bool enabled)
        {
            RenderSettings.fog = enabled;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.75f, 0.9f);
            RenderSettings.fogStartDistance = 150f;
            RenderSettings.fogEndDistance = 600f;
        }
    }
}
