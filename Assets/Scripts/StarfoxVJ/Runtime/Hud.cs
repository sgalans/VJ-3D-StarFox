using System;
using UnityEngine;
using UnityEngine.UI;

namespace StarfoxVJ
{
    /// <summary>In-game interface: shield bar, lives, bombs, laser level, reticle, boss bar, messages, pause and end panels.</summary>
    public class Hud : MonoBehaviour
    {
        RectTransform shieldFill;
        Image shieldFillImage;
        Text livesText, bombsText, laserText, hitsText, messageText, hintText;
        RectTransform reticle;
        Image fade;
        GameObject bossBar;
        RectTransform bossFill;
        GameObject pausePanel;
        GameObject endPanel;
        Text endTitle, endSubtitle;
        Button endPrimary, pauseResume;
        Action endPrimaryAction;
        float messageTimer;

        public static Hud Create(Action onResume, Action onMenu)
        {
            var canvas = Ui.CreateCanvas("HUD", 10);
            var hud = canvas.gameObject.AddComponent<Hud>();
            hud.Build(canvas.transform, onResume, onMenu);
            return hud;
        }

        void Build(Transform root, Action onResume, Action onMenu)
        {
            var topLeft = new Vector2(0f, 1f);
            var topRight = new Vector2(1f, 1f);
            var bottomLeft = new Vector2(0f, 0f);

            // Shield
            Ui.Text("ShieldLabel", root, "SHIELD", 30, TextAnchor.MiddleLeft, Color.white, topLeft, topLeft, new Vector2(40f, -30f), new Vector2(200f, 40f));
            Ui.Image("ShieldBack", root, topLeft, topLeft, new Vector2(40f, -75f), new Vector2(420f, 30f), new Color(0f, 0f, 0f, 0.6f));
            shieldFillImage = Ui.Image("ShieldFill", root, topLeft, topLeft, new Vector2(44f, -79f), new Vector2(412f, 22f), Color.green);
            shieldFill = shieldFillImage.rectTransform;

            // Lives, bombs, laser
            livesText = Ui.Text("Lives", root, "", 34, TextAnchor.MiddleRight, Color.white, topRight, topRight, new Vector2(-40f, -30f), new Vector2(400f, 44f));
            bombsText = Ui.Text("Bombs", root, "", 34, TextAnchor.MiddleRight, new Color(1f, 0.5f, 0.95f), topRight, topRight, new Vector2(-40f, -78f), new Vector2(400f, 44f));
            hitsText = Ui.Text("Hits", root, "", 34, TextAnchor.MiddleRight, Ui.Accent, topRight, topRight, new Vector2(-40f, -126f), new Vector2(400f, 44f));
            laserText = Ui.Text("Laser", root, "", 28, TextAnchor.MiddleLeft, new Color(0.5f, 1f, 0.5f), bottomLeft, bottomLeft, new Vector2(40f, 30f), new Vector2(500f, 40f));

            // Boss bar
            var bossBack = Ui.Image("BossBar", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(700f, 26f), new Color(0f, 0f, 0f, 0.6f));
            bossBar = bossBack.gameObject;
            var bossFillImg = Ui.Image("BossFill", bossBack.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(692f, 18f), new Color(1f, 0.25f, 0.35f));
            bossFill = bossFillImg.rectTransform;
            Ui.Text("BossLabel", bossBack.transform, "BOSS", 26, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(300f, 34f));
            bossBar.SetActive(false);

            // Messages
            messageText = Ui.Text("Message", root, "", 64, TextAnchor.MiddleCenter, Ui.Accent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1600f, 200f));
            hintText = Ui.Text("Hint", root, "", 26, TextAnchor.LowerCenter, new Color(1f, 1f, 1f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1400f, 80f));

            // Reticle: a square with a dot.
            var ret = Ui.Image("Reticle", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(56f, 56f), new Color(0.3f, 1f, 0.4f, 0.35f));
            reticle = ret.rectTransform;
            Ui.Image("ReticleDot", ret.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f), new Color(0.3f, 1f, 0.4f, 1f));
            ret.raycastTarget = false;

            // Fade (above everything in this canvas except panels)
            fade = Ui.Image("Fade", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f));
            Ui.Stretch(fade.rectTransform);
            fade.raycastTarget = false;

            // Pause panel
            var pause = Ui.Image("PausePanel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 460f), Ui.PanelColor);
            pausePanel = pause.gameObject;
            Ui.Text("PauseTitle", pause.transform, "PAUSED", 72, TextAnchor.MiddleCenter, Ui.Accent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(600f, 100f));
            pauseResume = Ui.Button(pause.transform, "Resume", new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), onResume);
            Ui.Button(pause.transform, "Main Menu", new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), onMenu);
            pausePanel.SetActive(false);

            // End panel (game over / mission complete)
            var end = Ui.Image("EndPanel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 520f), Ui.PanelColor);
            endPanel = end.gameObject;
            endTitle = Ui.Text("EndTitle", end.transform, "", 80, TextAnchor.MiddleCenter, Ui.Accent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(860f, 110f));
            endSubtitle = Ui.Text("EndSubtitle", end.transform, "", 32, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(860f, 60f));
            endPrimary = Ui.Button(end.transform, "Continue", new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), () => endPrimaryAction?.Invoke());
            Ui.Button(end.transform, "Main Menu", new Vector2(0.5f, 0.5f), new Vector2(0f, -140f), onMenu);
            endPanel.SetActive(false);
        }

        public void SetStats(float shieldFraction, int lives, int bombs, int laserLevel, int hits)
        {
            shieldFraction = Mathf.Clamp01(shieldFraction);
            shieldFill.sizeDelta = new Vector2(412f * shieldFraction, 22f);
            shieldFillImage.color = shieldFraction > 0.5f ? new Color(0.3f, 1f, 0.4f) : shieldFraction > 0.25f ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.25f, 0.2f);
            livesText.text = "SHIPS  x " + lives;
            bombsText.text = "BOMBS  x " + bombs;
            hitsText.text = "HITS  " + hits;
            laserText.text = laserLevel == 0 ? "LASER: SINGLE" : laserLevel == 1 ? "LASER: TWIN" : "LASER: HYPER";
        }

        public void SetBoss(bool visible, float fraction)
        {
            if (bossBar.activeSelf != visible) bossBar.SetActive(visible);
            if (visible) bossFill.sizeDelta = new Vector2(692f * Mathf.Clamp01(fraction), 18f);
        }

        public void SetReticle(Vector2 screenPosition, bool visible)
        {
            if (reticle.gameObject.activeSelf != visible) reticle.gameObject.SetActive(visible);
            if (visible) reticle.position = screenPosition;
        }

        public void ShowMessage(string text, float seconds = 2.5f)
        {
            messageText.text = text;
            messageTimer = seconds;
        }

        public void SetHint(string text) => hintText.text = text;

        public void SetFade(float alpha) => fade.color = new Color(0f, 0f, 0f, Mathf.Clamp01(alpha));

        public void ShowPause(bool show)
        {
            pausePanel.SetActive(show);
            if (show) Ui.Select(pauseResume);
        }

        public void ShowEnd(string title, string subtitle, string primaryLabel, Action primary)
        {
            endTitle.text = title;
            endSubtitle.text = subtitle;
            endPrimary.GetComponentInChildren<Text>().text = primaryLabel;
            endPrimaryAction = primary;
            endPanel.SetActive(true);
            endPanel.transform.SetAsLastSibling();
            Ui.Select(endPrimary);
        }

        public void HideEnd() => endPanel.SetActive(false);

        void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.unscaledDeltaTime;
                if (messageTimer <= 0f) messageText.text = "";
            }
        }
    }
}
