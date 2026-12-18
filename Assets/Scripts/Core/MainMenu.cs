using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Menú principal: el títol del joc i els botons Play, Controls, Settings, Credits i Quit, per sobre del
// nivell. De fons es veu l'inici del nivell amb el cotxe surant i la càmera que es
// balanceja a poc a poc al seu voltant.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el HUD i el cartell de checkpoint.
// Els textos i els botons es creen amb les funcions de MenuUI, compartides amb el menú de pausa.
public class MainMenu : MonoBehaviour
{
    public float swayAngle = 35f;        // graus que la càmera es mou cap a cada costat
    public float swaySpeed = 0.25f;      // radiants per segon del balanceig
    public float bobHeight = 0.25f;      // metres que el cotxe puja i baixa
    public float bobSpeed = 1.5f;

    GameManager gameManager;
    GameObject mainButtons;              // Play, Controls, Settings, Credits i Quit
    GameObject controlsPanel;            // la llista de tecles, amb el botó Back
    GameObject creditsPanel;             // els crèdits, amb el botó Back
    SettingsPanel settingsPanel;         // volums i pantalla completa
    GameObject playButton;
    GameObject controlsBackButton;
    GameObject creditsBackButton;
    RectTransform title;

    // Fons: la càmera i el cotxe es mouen mentre el menú és obert.
    Transform cameraTransform;
    CameraFollow cameraFollow;
    Transform ship;
    Vector3 cameraBasePosition;          // on era la càmera abans d'obrir el menú (local al raïl)
    Quaternion cameraBaseRotation;
    bool closed = false;

    // Text dels crèdits. Les etiquetes <color> i <size> són de TextMeshPro: els títols de
    // cada apartat van en daurat i una mica més grans.
    const string creditsText =
        "<size=40><color=#FFD94D>PROGRAMMING</color></size>\n" +
        "Sergi Galan Soler\n Oriol València Comellas\n\n" +
        "<size=40><color=#FFD94D>LEVEL DESIGN</color></size>\n" +
        "Sergi Galan Soler\n Oriol València Comellas\n\n" +
        "<size=40><color=#FFD94D>BOSS DESIGN</color></size>\n" +
        "Sergi Galan Soler\n Oriol València Comellas\n\n" +
        "<size=40><color=#FFD94D>3D MODELS</color></size>\n" +
        "Mages, barrel, crate and HUD icons\nSergi Galan Soler\nOriol València Comellas\n\n" +
        "<size=40><color=#FFD94D>VISUAL EFFECTS</color></size>\n" +
        "Particles and animations\n Sergi Galan Soler\n\n" +
        "<size=40><color=#FFD94D>SOUND EFFECTS</color></size>\n" +
        "Sergi Galan Soler\n\n" +
        "<size=40><color=#FFD94D>MUSIC</color></size>\n" +
        "Ievgen Poltavskyi (HitsLabs)\nOriol València Comellas\n\n" +
        "<size=40><color=#FFD94D>EXTERNAL MODELS</color></size>\n" +
        "Flying car\nLow Poly Free Vehicles Pack, by Palmov Island\n\n" +
        "Trees and rocks\n986 Models - Low Poly Trees & Forest Survival, by CarrotTrain\n\n" +
        "Maces\n3D Maces, by TridentGame\n\n" +
        "Lantern\nAnimated Candles Lanterns, by PolyKebap\n\n" +
        "Crystal and bomb\nSimple Gems and Items Ultimate Animated Customizable Pack, by BenjaTheMaker\n\n" +
        "Castle\nCastle Pack by ProGru, by ProGru\nDungeon Modular Pack\n\n" +
        "City buildings\n(HDRP) NYC-like City Buildings Set (PBR), by Marcin's Assets\nCity Voxel Pack, by PoeMe\n\n" +
        "Street lights\nStreet Lights Pack 01, by Sat Productions\n\n" +
        "<size=40><color=#FFD94D>MADE WITH</color></size>\n" +
        "Unity\nBlender\nTextMesh Pro\n\n" +
        "<size=40><color=#FFD94D>VIDEOGAMES (VJ)</color></size>\n" +
        "FIB - UPC\nCourse 2026/27\n\n\n" +
        "<size=48><color=#FFD94D>THANKS FOR PLAYING!</color></size>";

    // Crea el menú com a fill de "parent", just per sota de la imatge del fos perquè
    // el fos a negre també el tapi. "buttonTemplate" és el botó que es copia.
    public static MainMenu Create(Transform parent, int siblingIndex, GameManager gameManager,
                                  Button buttonTemplate, Transform ship)
    {
        GameObject root = MenuUI.CreateGroup("MainMenu", parent);
        root.transform.SetSiblingIndex(siblingIndex);

        MainMenu menu = root.AddComponent<MainMenu>();
        menu.gameManager = gameManager;
        menu.ship = ship;
        menu.Build(buttonTemplate);
        menu.SetUpBackground();
        return menu;
    }

    void Build(Button buttonTemplate)
    {
        MenuUI.CreateVeil(transform, 0.35f);

        // Títol: el nom del joc de la configuració del projecte, amb una ombra a sota.
        // L'ombra va primer perquè Unity dibuixa els germans en ordre i el text quedi a sobre.
        title = MenuUI.CreateText("Title", transform, "", 110f, MenuUI.Gold, new Vector2(0f, 200f),
                           new Vector2(1200f, 160f)).rectTransform;
        Vector2 titleSize = new Vector2(1200f, 160f);
        MenuUI.CreateText("Shadow", title, Application.productName, 110f, new Color(0f, 0f, 0f, 0.7f),
                   new Vector2(5f, -5f), titleSize).fontStyle = FontStyles.Bold;
        MenuUI.CreateText("Text", title, Application.productName, 110f, MenuUI.Gold,
                   Vector2.zero, titleSize).fontStyle = FontStyles.Bold;

        // Botons del menú, en columna sota el títol.
        mainButtons = MenuUI.CreateGroup("Buttons", transform);
        playButton = MenuUI.CreateButton(buttonTemplate, mainButtons.transform, "Play", new Vector2(0f, -10f), Play);
        MenuUI.CreateButton(buttonTemplate, mainButtons.transform, "Controls", new Vector2(0f, -80f), ShowControls);
        MenuUI.CreateButton(buttonTemplate, mainButtons.transform, "Settings", new Vector2(0f, -150f), ShowSettings);
        MenuUI.CreateButton(buttonTemplate, mainButtons.transform, "Credits", new Vector2(0f, -220f), ShowCredits);
        MenuUI.CreateButton(buttonTemplate, mainButtons.transform, "Quit", new Vector2(0f, -290f), Quit);

        // Panell de controls, amagat fins que es prem el botó.
        controlsPanel = MenuUI.CreateGroup("Controls", transform);
        MenuUI.CreateText("Heading", controlsPanel.transform, "CONTROLS", 48f, MenuUI.Gold,
                   new Vector2(0f, 80f), new Vector2(800f, 70f)).fontStyle = FontStyles.Bold;

        string[] keys = { "W A S D", "Mouse", "Left click", "Right click", "Space" };
        string[] actions = { "Move", "Aim", "Laser (hold to keep firing)", "Bomb", "Barrel roll" };
        for (int i = 0; i < keys.Length; i++)
        {
            float y = 20f - i * 40f;
            TextMeshProUGUI key = MenuUI.CreateText("Key", controlsPanel.transform, keys[i], 30f, Color.white,
                                             new Vector2(-170f, y), new Vector2(300f, 40f));
            key.alignment = TextAlignmentOptions.Right;
            key.fontStyle = FontStyles.Bold;
            TextMeshProUGUI action = MenuUI.CreateText("Action", controlsPanel.transform, actions[i], 30f,
                                                new Color(1f, 1f, 1f, 0.8f), new Vector2(230f, y),
                                                new Vector2(460f, 40f));
            action.alignment = TextAlignmentOptions.Left;
        }
        controlsBackButton = MenuUI.CreateButton(buttonTemplate, controlsPanel.transform, "Back",
                                                 new Vector2(0f, -230f), HidePanels);
        controlsPanel.SetActive(false);

        // Panell de crèdits: el títol a dalt i el text que puja a poc a poc a sota.
        // El títol del joc s'amaga mentre és obert (ShowPanel) per deixar-hi lloc.
        creditsPanel = MenuUI.CreateGroup("Credits", transform);
        MenuUI.CreateText("Heading", creditsPanel.transform, "CREDITS", 48f, MenuUI.Gold,
                   new Vector2(0f, 250f), new Vector2(800f, 70f)).fontStyle = FontStyles.Bold;
        CreditsRoll.Create(creditsPanel.transform, new Vector2(0f, 0f), new Vector2(1000f, 400f), creditsText);
        creditsBackButton = MenuUI.CreateButton(buttonTemplate, creditsPanel.transform, "Back",
                                                new Vector2(0f, -270f), HidePanels);
        creditsPanel.SetActive(false);

        // Fos curt en canviar entre els botons i els panells, perquè no canviïn de cop.
        mainButtons.AddComponent<PanelFade>().fadeTime = 0.2f;
        controlsPanel.AddComponent<PanelFade>().fadeTime = 0.2f;
        creditsPanel.AddComponent<PanelFade>().fadeTime = 0.2f;

        // Panell de Settings, el mateix que al menú de pausa.
        settingsPanel = SettingsPanel.Create(transform, buttonTemplate, HidePanels);

        MenuUI.Select(playButton);
    }

    // La càmera deixa de seguir la nau mentre el menú és obert: la mou aquest script.
    void SetUpBackground()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        cameraTransform = cam.transform;
        cameraFollow = cam.GetComponent<CameraFollow>();
        if (cameraFollow != null)
            cameraFollow.enabled = false;

        cameraBasePosition = cameraTransform.localPosition;
        cameraBaseRotation = cameraTransform.localRotation;
    }

    void Update()
    {
        // El títol batega una mica perquè la pantalla no sembli aturada.
        title.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(Time.time * 2f));

        // Esc a qualsevol panell (controls, settings o crèdits) torna als botons.
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && !mainButtons.activeSelf)
        {
            AudioManager.Play(Sfx.UiClick);
            HidePanels();
        }
    }

    // LateUpdate perquè el raïl ja hagi col·locat la càmera en aquest fotograma.
    void LateUpdate()
    {
        if (closed)
            return;

        // El cotxe sura amunt i avall.
        if (ship != null)
            ship.localPosition = new Vector3(0f, bobHeight * Mathf.Sin(Time.time * bobSpeed), 0f);

        // La càmera gira a poc a poc d'un costat a l'altre al voltant del cotxe, a la mateixa
        // distància d'on és durant la partida, i mira una mica per davant del cotxe.
        if (cameraTransform != null)
        {
            float angle = swayAngle * Mathf.Sin(Time.time * swaySpeed);
            Vector3 position = Quaternion.AngleAxis(angle, Vector3.up) * cameraBasePosition;
            Vector3 lookAt = new Vector3(0f, 0f, 10f);
            cameraTransform.localPosition = position;
            cameraTransform.localRotation = Quaternion.LookRotation(lookAt - position, Vector3.up);
        }
    }

    // El GameManager la crida quan la pantalla ja és negra: amaga el menú i ho deixa tot
    // com estaria si la partida comencés sense menú.
    public void Close()
    {
        closed = true;
        gameObject.SetActive(false);

        if (ship != null)
            ship.localPosition = Vector3.zero;

        if (cameraTransform != null)
        {
            cameraTransform.localPosition = cameraBasePosition;
            cameraTransform.localRotation = cameraBaseRotation;
        }
        if (cameraFollow != null)
            cameraFollow.enabled = true;
    }

    void Play()
    {
        gameManager.StartGame();
    }

    void ShowControls()
    {
        ShowPanel(controlsPanel, controlsBackButton);
    }

    void ShowCredits()
    {
        ShowPanel(creditsPanel, creditsBackButton);
    }

    void ShowSettings()
    {
        mainButtons.SetActive(false);
        title.gameObject.SetActive(false);
        settingsPanel.Show();
    }

    // Amaga els botons i mostra un dels panells, amb el seu botó Back seleccionat.
    // També amaga el títol del joc, perquè els panells necessiten tota la pantalla.
    void ShowPanel(GameObject panel, GameObject back)
    {
        mainButtons.SetActive(false);
        title.gameObject.SetActive(false);
        panel.SetActive(true);
        MenuUI.Select(back);
    }

    // Tanca el panell obert i torna als botons.
    void HidePanels()
    {
        controlsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        settingsPanel.Hide();
        title.gameObject.SetActive(true);
        mainButtons.SetActive(true);
        MenuUI.Select(playButton);
    }

    void Quit()
    {
#if UNITY_EDITOR
        // A l'editor Application.Quit no fa res: aturem el mode Play.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
