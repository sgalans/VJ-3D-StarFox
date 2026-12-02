using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarfoxVJ
{
    /// <summary>
    /// The only component placed in each scene. It stores the asset references (set in the
    /// Inspector) and builds the screen. To use real models later, assign them here.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        public enum ScreenKind { Menu, Game, Credits }

        public ScreenKind screen = ScreenKind.Menu;

        [Header("Assets (optional, placeholders are used when empty)")]
        public Material baseMaterial;
        public Material skybox;
        public AudioClip music;
        public GameObject shipModel;
        [Tooltip("Rotate the ship model if it does not face +Z.")]
        public float shipModelYaw;
        public GameObject[] asteroidPrefabs = new GameObject[0];

        void Awake()
        {
            GameAssets.BaseMaterial = baseMaterial;
            GameAssets.Skybox = skybox;
            GameAssets.Music = music;
            GameAssets.ShipModel = shipModel;
            GameAssets.ShipModelYaw = shipModelYaw;
            GameAssets.AsteroidPrefabs = asteroidPrefabs ?? new GameObject[0];

            if (skybox != null) RenderSettings.skybox = skybox;
            Sfx.Create(music);

            switch (screen)
            {
                case ScreenKind.Game: gameObject.AddComponent<GameManager>(); break;
                case ScreenKind.Credits: gameObject.AddComponent<CreditsScreen>(); break;
                default: gameObject.AddComponent<MenuScreen>(); break;
            }
        }
    }
}
