using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarfoxVJ
{
    /// <summary>Main menu: Play, Credits, Quit, with the ship spinning in the background.</summary>
    public class MenuScreen : MonoBehaviour
    {
        void Start()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            SceneSetup.CreateLight();
            SceneSetup.ConfigureFog(false);
            var cam = SceneSetup.CreateCamera("Main Camera");
            cam.transform.position = new Vector3(0f, 1.2f, -7f);
            cam.transform.LookAt(new Vector3(2.2f, 0f, 0f));

            var ship = new GameObject("MenuShip");
            ship.transform.position = new Vector3(2.4f, 0f, 0f);
            GameAssets.CreateShipVisual(ship.transform, 4f);
            var spin = ship.AddComponent<Spinner>();
            spin.degreesPerSecond = new Vector3(0f, 35f, 0f);

            var canvas = Ui.CreateCanvas("MenuCanvas", 0).transform;
            Ui.EnsureEventSystem();
            var left = new Vector2(0f, 0.5f);
            Ui.Text("Title", canvas, GameInfo.Title, 110, TextAnchor.MiddleLeft, Ui.Accent, left, left, new Vector2(120f, 260f), new Vector2(1200f, 160f));
            Ui.Text("Subtitle", canvas, GameInfo.Subtitle, 34, TextAnchor.MiddleLeft, Color.white, left, left, new Vector2(124f, 170f), new Vector2(1200f, 60f));

            var play = Ui.Button(canvas, "Play", left, new Vector2(330f, 20f), () => SceneManager.LoadScene(SceneNames.Game));
            Ui.Button(canvas, "Credits", left, new Vector2(330f, -80f), () => SceneManager.LoadScene(SceneNames.Credits));
            Ui.Button(canvas, "Quit", left, new Vector2(330f, -180f), Quit);
            play.name = "PlayButton";
            Ui.Select(play);

            Ui.Text("Footer", canvas, "VJ – Videojocs · FIB UPC · 2026/27", 24, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.7f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 24f), new Vector2(900f, 40f));
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
