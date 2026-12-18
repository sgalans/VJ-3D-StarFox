using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Panell de Settings: volum general, de la música i dels efectes, i pantalla completa.
// Cada fila té el nom, un botó "<", el valor i un botó ">". Fem servir botons i no
// barres lliscants perquè són còpies del mateix botó que la resta dels menús, i així
// es veuen igual i també es poden fer servir amb les fletxes i Enter.
// El fan servir el menú principal i el de pausa, cadascun amb la seva còpia.
public class SettingsPanel : MonoBehaviour
{
    // Valors que té cada volum la primera vegada que s'obre el joc, de 0 a 1. Després es fan
    // servir els que el jugador ha triat, guardats amb PlayerPrefs. Són constants i no camps
    // de l'Inspector perquè el panell es crea per codi i l'AudioManager els necessita abans.
    public const float DefaultMasterVolume = 0.5f;
    public const float DefaultMusicVolume = 0.3f;
    public const float DefaultEffectsVolume = 0.5f;

    const float volumeStep = 0.1f;       // cada clic puja o baixa un 10 %

    TextMeshProUGUI[] volumeTexts = new TextMeshProUGUI[3];   // un per a cada VolumeType
    TextMeshProUGUI fullscreenText;
    GameObject firstButton;              // el que queda seleccionat en obrir el panell
    bool fullscreen;
    GameObject lowerButton;              // l'últim botó "<" creat

    // "onBack" és la funció que es crida amb el botó Back, que torna al menú d'on venim.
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

        // Les funcions dels botons no poden rebre paràmetres, per això n'hi ha una per botó.
        firstButton = CreateRow(buttonTemplate, "Master", 110f, LowerMaster, RaiseMaster, 0);
        CreateRow(buttonTemplate, "Music", 30f, LowerMusic, RaiseMusic, 1);
        CreateRow(buttonTemplate, "Effects", -50f, LowerEffects, RaiseEffects, 2);
        fullscreenText = CreateRowText(buttonTemplate, "Fullscreen", -130f, ToggleFullscreen, ToggleFullscreen);

        MenuUI.CreateButton(buttonTemplate, transform, "Back", new Vector2(0f, -230f), onBack);
    }

    // Una fila de volum. Guardem el text del valor per poder-lo canviar després.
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

    // Els botons "<" i ">" són com els altres, però quadrats.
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

    // Escriu els valors actuals: els volums en percentatge.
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

    // Screen.fullScreen no canvia fins al fotograma següent, per això guardem
    // el valor nosaltres. A l'editor no fa res, només a la build.
    void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Screen.fullScreen = fullscreen;
        Refresh();
    }
}
