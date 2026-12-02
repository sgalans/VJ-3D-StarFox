using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarfoxVJ
{
    /// <summary>Scrolling credits; Esc, Enter or the button go back to the menu.</summary>
    public class CreditsScreen : MonoBehaviour
    {
        RectTransform scroll;
        float startY;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            SceneSetup.CreateLight();
            var cam = SceneSetup.CreateCamera("Main Camera");
            var spinCam = cam.gameObject.AddComponent<Spinner>();
            spinCam.degreesPerSecond = new Vector3(0f, 4f, 0f);

            var canvas = Ui.CreateCanvas("CreditsCanvas", 0).transform;
            Ui.EnsureEventSystem();

            string authors = string.Join("\n", GameInfo.Authors);
            string body =
                GameInfo.Title + "\n\n\n" +
                "DEVELOPED BY\n" + authors + "\n\n\n" +
                "COURSE\nVJ – Videojocs\nFacultat d'Informàtica de Barcelona (UPC)\n2026/27 Q1\n\n\n" +
                "INSPIRED BY\nStar Fox 64 (Nintendo, 1997)\n\n\n" +
                "MUSIC\nMesmerizing Galaxy Loop\n\n\n" +
                "SOUND EFFECTS\nSynthesised in-game\n\n\n" +
                "ENGINE\nUnity 6\n\n\n" +
                "THANKS FOR PLAYING";

            var text = Ui.Text("CreditsText", canvas, body, 44, TextAnchor.UpperCenter, Color.white,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1400f, 2600f));
            scroll = text.rectTransform;
            startY = 0f;

            var back = Ui.Button(canvas, "Back", new Vector2(1f, 0f), new Vector2(-260f, 70f), Back);
            Ui.Select(back);
        }

        void Update()
        {
            var y = scroll.anchoredPosition.y + 70f * Time.deltaTime;
            if (y > 2600f + 1080f) y = startY;
            scroll.anchoredPosition = new Vector2(0f, y);

            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Back();
        }

        static void Back() => SceneManager.LoadScene(SceneNames.Menu);
    }
}
