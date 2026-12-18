using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Panell de Settings: volums i pantalla completa.
// Cada fila té botons < i > com els dels menús, i així també funcionen amb les fletxes.
// El fan servir el menú principal i la pausa.
public class SettingsPanel : MonoBehaviour
{
    // Volums inicials, de 0 a 1. Després es fan servir els guardats amb PlayerPrefs.
    public const float DefaultMasterVolume = 0.5f;
    public const float DefaultMusicVolume = 0.3f;
    public const float DefaultEffectsVolume = 0.5f;

    const float volumeStep = 0.1f;       // 10 % per clic

    TextMeshProUGUI[] volumeTexts = new TextMeshProUGUI[3];
    TextMeshProUGUI fullscreenText;
    GameObject firstButton;              // seleccionat en obrir el panell
    bool fullscreen;
    GameObject lowerButton;

    // onBack es crida amb el botó Back.
    public static SettingsPanel Create(Transform parent, Button buttonTemplate, UnityAction onBack)
    {
        GameObject root = MenuUI.CreateGroup("Settings", parent);
        SettingsPanel panel = root.AddComponent<SettingsPanel>();
        panel.Build(buttonTemplate, onBack);
        root.AddComponent<PanelFade>().fadeTime = 0.2f;
        root.SetActive(false);
        return panel;
    }

    void Build(Button buttonTemplate, UnityAction onBack)
    {
        MenuUI.CreateText("Heading", transform, "SETTINGS", 48f, MenuUI.Gold,
                          new Vector2(0f, 200f), new Vector2(800f, 70f)).fontStyle = FontStyles.Bold;

        // Les funcions dels botons no reben paràmetres, per això n'hi ha una per botó.
        firstButton = CreateRow(buttonTemplate, "Master", 110f, LowerMaster, RaiseMaster, 0);
        CreateRow(buttonTemplate, "Music", 30f, LowerMusic, RaiseMusic, 1);
        CreateRow(buttonTemplate, "Effects", -50f, LowerEffects, RaiseEffects, 2);
        fullscreenText = CreateRowText(buttonTemplate, "Fullscreen", -130f, ToggleFullscreen, ToggleFullscreen);

        MenuUI.CreateButton(buttonTemplate, transform, "Back", new Vector2(0f, -230f), onBack);
    }

    GameObject CreateRow(Button template, string label, float y, UnityAction lower, UnityAction raise, int index)
    {
        volumeTexts[index] = CreateRowText(template, label, y, lower, raise);
        return lowerButton;
    }

    TextMeshProUGUI CreateRowText(Button template, string label, float y, UnityAction lower, UnityAction raise)
    {
        TextMeshProUGUI name = MenuUI.CreateText("Label", transform, label, 32f, Color.white,
                                                 new Vector2(-190f, y), new Vector2(300f, 50f));
        name.alignment = TextAlignmentOptions.Right;
        name.fontStyle = FontStyles.Bold;

        lowerButton = CreateSmallButton(template, "<", new Vector2(60f, y), lower);
        CreateSmallButton(template, ">", new Vector2(260f, y), raise);

        return MenuUI.CreateText("Value", transform, "", 32f, MenuUI.Gold,
                                 new Vector2(160f, y), new Vector2(130f, 50f));
    }

    GameObject CreateSmallButton(Button template, string label, Vector2 position, UnityAction action)
    {
        GameObject button = MenuUI.CreateButton(template, transform, label, position, action);
        button.GetComponent<RectTransform>().sizeDelta = new Vector2(60f, 60f);
        return button;
    }

    public void Show()
    {
        fullscreen = Screen.fullScreen;
        gameObject.SetActive(true);
        Refresh();
        MenuUI.Select(firstButton);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public bool IsOpen()
    {
        return gameObject.activeSelf;
    }

    void Refresh()
    {
        for (int i = 0; i < volumeTexts.Length; i++)
        {
            float volume = AudioManager.GetVolume((VolumeType)i);
            volumeTexts[i].text = Mathf.RoundToInt(volume * 100f) + "%";
        }

        if (fullscreen)
            fullscreenText.text = "On";
        else
            fullscreenText.text = "Off";
    }

    void ChangeVolume(VolumeType type, float amount)
    {
        AudioManager.SetVolume(type, AudioManager.GetVolume(type) + amount);
        Refresh();
    }

    void LowerMaster() { ChangeVolume(VolumeType.Master, -volumeStep); }
    void RaiseMaster() { ChangeVolume(VolumeType.Master, volumeStep); }
    void LowerMusic() { ChangeVolume(VolumeType.Music, -volumeStep); }
    void RaiseMusic() { ChangeVolume(VolumeType.Music, volumeStep); }
    void LowerEffects() { ChangeVolume(VolumeType.Effects, -volumeStep); }
    void RaiseEffects() { ChangeVolume(VolumeType.Effects, volumeStep); }

    // Screen.fullScreen no canvia fins al fotograma següent, per això el guardem.
    // A l'editor no fa res.
    void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Screen.fullScreen = fullscreen;
        Refresh();
    }
}
