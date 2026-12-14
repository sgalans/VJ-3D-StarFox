using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Menú principal: el títol del joc i els botons Play, Controls i Quit, per sobre del
// nivell. De fons es veu l'inici del nivell amb el cotxe surant i la càmera que es
// balanceja a poc a poc al seu voltant.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el HUD i el cartell de checkpoint.
// Els botons són còpies del botó "Play again" del game over, perquè tinguin el mateix estil.
public class MainMenu : MonoBehaviour
{
    public float swayAngle = 35f;        // graus que la càmera es mou cap a cada costat
    public float swaySpeed = 0.25f;      // radiants per segon del balanceig
    public float bobHeight = 0.25f;      // metres que el cotxe puja i baixa
    public float bobSpeed = 1.5f;

    static readonly Color gold = new Color(1f, 0.85f, 0.3f);   // daurat, com el cartell de checkpoint

    GameManager gameManager;
    GameObject mainButtons;              // Play, Controls i Quit
    GameObject controlsPanel;            // la llista de tecles, amb el botó Back
    GameObject playButton;
    GameObject backButton;
    RectTransform title;

    // Fons: la càmera i el cotxe es mouen mentre el menú és obert.
    Transform cameraTransform;
    CameraFollow cameraFollow;
    Transform ship;
    Vector3 cameraBasePosition;          // on era la càmera abans d'obrir el menú (local al raïl)
    Quaternion cameraBaseRotation;
    bool closed = false;

    // Crea el menú com a fill de "parent", just per sota de la imatge del fos perquè
    // el fos a negre també el tapi. "buttonTemplate" és el botó que es copia.
    public static MainMenu Create(Transform parent, int siblingIndex, GameManager gameManager,
                                  Button buttonTemplate, Transform ship)
    {
        GameObject root = new GameObject("MainMenu", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        root.transform.SetSiblingIndex(siblingIndex);
        Stretch(root.GetComponent<RectTransform>());

        MainMenu menu = root.AddComponent<MainMenu>();
        menu.gameManager = gameManager;
        menu.ship = ship;
        menu.Build(buttonTemplate);
        menu.SetUpBackground();
        return menu;
    }

    void Build(Button buttonTemplate)
    {
        // Un vel fosc per sobre del nivell, perquè el text es llegeixi bé.
        GameObject veil = new GameObject("Veil", typeof(RectTransform));
        veil.transform.SetParent(transform, false);
        Stretch(veil.GetComponent<RectTransform>());
        Image veilImage = veil.AddComponent<Image>();
        veilImage.color = new Color(0f, 0f, 0f, 0.35f);
        veilImage.raycastTarget = false;

        // Títol: el nom del joc de la configuració del projecte, amb una ombra a sota.
        // L'ombra va primer perquè Unity dibuixa els germans en ordre i el text quedi a sobre.
        title = CreateText("Title", transform, "", 110f, gold, new Vector2(0f, 200f),
                           new Vector2(1200f, 160f)).rectTransform;
        Vector2 titleSize = new Vector2(1200f, 160f);
        CreateText("Shadow", title, Application.productName, 110f, new Color(0f, 0f, 0f, 0.7f),
                   new Vector2(5f, -5f), titleSize).fontStyle = FontStyles.Bold;
        CreateText("Text", title, Application.productName, 110f, gold,
                   Vector2.zero, titleSize).fontStyle = FontStyles.Bold;

        // Botons del menú, en columna sota el títol.
        mainButtons = CreateGroup("Buttons");
        playButton = CreateButton(buttonTemplate, mainButtons.transform, "Play", new Vector2(0f, -10f), Play);
        CreateButton(buttonTemplate, mainButtons.transform, "Controls", new Vector2(0f, -90f), ShowControls);
        CreateButton(buttonTemplate, mainButtons.transform, "Quit", new Vector2(0f, -170f), Quit);

        // Panell de controls, amagat fins que es prem el botó.
        controlsPanel = CreateGroup("Controls");
        CreateText("Heading", controlsPanel.transform, "CONTROLS", 48f, gold,
                   new Vector2(0f, 80f), new Vector2(800f, 70f)).fontStyle = FontStyles.Bold;

        string[] keys = { "W A S D", "Mouse", "Left click", "Right click", "Space" };
        string[] actions = { "Move", "Aim", "Laser (hold to keep firing)", "Bomb", "Barrel roll" };
        for (int i = 0; i < keys.Length; i++)
        {
            float y = 20f - i * 40f;
            TextMeshProUGUI key = CreateText("Key", controlsPanel.transform, keys[i], 30f, Color.white,
                                             new Vector2(-170f, y), new Vector2(300f, 40f));
            key.alignment = TextAlignmentOptions.Right;
            key.fontStyle = FontStyles.Bold;
            TextMeshProUGUI action = CreateText("Action", controlsPanel.transform, actions[i], 30f,
                                                new Color(1f, 1f, 1f, 0.8f), new Vector2(230f, y),
                                                new Vector2(460f, 40f));
            action.alignment = TextAlignmentOptions.Left;
        }
        backButton = CreateButton(buttonTemplate, controlsPanel.transform, "Back", new Vector2(0f, -230f), HideControls);
        controlsPanel.SetActive(false);

        Select(playButton);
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

        // Esc al panell de controls torna als botons.
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && controlsPanel.activeSelf)
            HideControls();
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
        mainButtons.SetActive(false);
        controlsPanel.SetActive(true);
        Select(backButton);
    }

    void HideControls()
    {
        controlsPanel.SetActive(false);
        mainButtons.SetActive(true);
        Select(playButton);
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

    // Deixa un botó seleccionat perquè el menú també es pugui fer servir amb les fletxes i Enter.
    void Select(GameObject button)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button);
    }

    // Grup buit que ocupa tota la pantalla, per poder amagar diversos elements alhora.
    GameObject CreateGroup(string name)
    {
        GameObject group = new GameObject(name, typeof(RectTransform));
        group.transform.SetParent(transform, false);
        Stretch(group.GetComponent<RectTransform>());
        return group;
    }

    // Copia el botó de mostra, li canvia el text i fa que cridi "action" en lloc del que cridava.
    GameObject CreateButton(Button template, Transform parent, string label, Vector2 position,
                            UnityEngine.Events.UnityAction action)
    {
        Button button = Instantiate(template, parent);
        button.name = label + "Button";

        // Un esdeveniment nou treu també la crida a RestartGame posada a l'Inspector.
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);

        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;

        TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null)
            text.text = label;

        return button.gameObject;
    }

    TextMeshProUGUI CreateText(string name, Transform parent, string content, float size, Color color,
                               Vector2 position, Vector2 boxSize)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = boxSize;

        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;   // que no tapi els clics als botons
        return text;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
