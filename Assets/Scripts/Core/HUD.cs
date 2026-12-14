using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD de la partida: barra d'escut, vides i bombes, a la cantonada de dalt a l'esquerra.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el cartell de checkpoint.
// Cada fotograma llegeix els valors de PlayerHealth, GameManager i PlayerShooting.
public class HUD : MonoBehaviour
{
    public float barSpeed = 3f;          // com de ràpid la barra arriba al valor nou (per segon)
    public float trailDelay = 0.4f;      // segons que la part perduda es queda quieta abans de buidar-se
    public float trailSpeed = 0.6f;      // com de ràpid es buida la part perduda (fracció per segon)
    public float flashTime = 0.3f;       // durada del parpelleig d'un número quan canvia

    // Colors de la barra segons quant escut queda.
    static readonly Color fullColor = new Color(0.3f, 0.85f, 1f);    // blau clar, com un escut màgic
    static readonly Color lowColor = new Color(1f, 0.25f, 0.2f);     // vermell quan queda poc
    static readonly Color trailColor = new Color(1f, 1f, 1f, 0.85f); // blanc: el mal que acabem de rebre
    static readonly Color gold = new Color(1f, 0.85f, 0.3f);         // daurat, com el cartell de checkpoint

    GameManager gameManager;
    PlayerHealth playerHealth;
    PlayerShooting playerShooting;

    RectTransform barFill;               // part de la barra que mostra l'escut que queda
    RectTransform barTrail;              // part blanca darrere que mostra l'escut que s'acaba de perdre
    Image barFillImage;
    TextMeshProUGUI shieldText;
    TextMeshProUGUI livesText;
    TextMeshProUGUI bombsText;

    float shownShield = 1f;              // fracció d'escut que mostra la barra (de 0 a 1)
    float shownTrail = 1f;               // fracció fins on arriba la part blanca
    float trailWaitUntil = 0f;           // moment a partir del qual la part blanca comença a baixar
    int lastLives = -1;
    int lastBombs = -1;
    float livesFlashUntil = 0f;
    float bombsFlashUntil = 0f;

    // Crea el HUD com a fill de "parent", just per sota de la imatge del fos perquè
    // el fos a negre també el tapi.
    public static HUD Create(Transform parent, int siblingIndex, GameManager gameManager,
                             PlayerHealth playerHealth, PlayerShooting playerShooting)
    {
        GameObject root = new GameObject("HUD", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        root.transform.SetSiblingIndex(siblingIndex);

        // Ocupa tota la pantalla, així els fills es poden enganxar a qualsevol cantonada.
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        HUD hud = root.AddComponent<HUD>();
        hud.gameManager = gameManager;
        hud.playerHealth = playerHealth;
        hud.playerShooting = playerShooting;
        hud.Build();
        return hud;
    }

    // Munta tots els elements del HUD a la cantonada de dalt a l'esquerra.
    void Build()
    {
        // Rètol "SHIELD" a sobre de la barra.
        CreateText("ShieldLabel", "SHIELD", new Vector2(30f, -20f), new Vector2(200f, 30f),
                   22, Color.white, TextAlignmentOptions.Left);

        // Barra: un fons fosc, a sobre la part blanca (el mal recent) i a sobre de tot l'escut que queda.
        RectTransform barBack = CreateRect("ShieldBar", transform, new Vector2(30f, -50f), new Vector2(260f, 22f));
        CreateImage(barBack.gameObject, new Color(0f, 0f, 0f, 0.6f));

        barTrail = CreateBarPart("Trail", barBack);
        CreateImage(barTrail.gameObject, trailColor);

        barFill = CreateBarPart("Fill", barBack);
        barFillImage = CreateImage(barFill.gameObject, fullColor);

        // Número de l'escut a dins de la barra, a la dreta.
        shieldText = CreateText("ShieldValue", "", Vector2.zero, Vector2.zero, 18, Color.white,
                                TextAlignmentOptions.Right);
        RectTransform shieldRect = shieldText.rectTransform;
        shieldRect.SetParent(barBack, false);
        shieldRect.anchorMin = Vector2.zero;
        shieldRect.anchorMax = Vector2.one;
        shieldRect.offsetMin = new Vector2(0f, 0f);
        shieldRect.offsetMax = new Vector2(-8f, 0f);

        // Vides i bombes, una al costat de l'altra, a sota de la barra.
        livesText = CreateText("Lives", "", new Vector2(30f, -82f), new Vector2(130f, 34f),
                               24, Color.white, TextAlignmentOptions.Left);
        bombsText = CreateText("Bombs", "", new Vector2(170f, -82f), new Vector2(130f, 34f),
                               24, Color.white, TextAlignmentOptions.Left);
    }

    void Update()
    {
        // En el game over el panell ja ho diu tot: amaguem el HUD perquè no hi faci nosa.
        // Ho fem amagant els fills i no aquest objecte, perquè l'Update es continuï cridant.
        bool visible = gameManager.GetState() != GameManager.GameState.GameOver;
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(visible);
        if (!visible)
            return;

        UpdateShield();
        UpdateLives();
        UpdateBombs();
    }

    void UpdateShield()
    {
        int shield = playerHealth.GetShield();
        float target = Mathf.Clamp01((float)shield / playerHealth.maxShield);

        // Si hem perdut escut, la part blanca es queda un moment on era abans,
        // perquè es vegi quant mal ha fet el cop.
        if (target < shownShield)
            trailWaitUntil = Time.time + trailDelay;

        // La barra va cap al valor nou a poc a poc. Si l'escut puja (en reaparèixer),
        // la part blanca puja amb ella.
        shownShield = Mathf.MoveTowards(shownShield, target, barSpeed * Time.deltaTime);
        if (shownTrail < shownShield)
            shownTrail = shownShield;
        else if (Time.time >= trailWaitUntil)
            shownTrail = Mathf.MoveTowards(shownTrail, shownShield, trailSpeed * Time.deltaTime);

        SetBarWidth(barFill, shownShield);
        SetBarWidth(barTrail, shownTrail);

        // El color passa de blau a vermell a mesura que l'escut baixa. Per sota del 25 %
        // la barra parpelleja per avisar que el pròxim cop pot costar una vida.
        Color color = Color.Lerp(lowColor, fullColor, shownShield);
        if (shownShield < 0.25f && shownShield > 0f)
            color = Color.Lerp(color, Color.white, Mathf.PingPong(Time.time * 4f, 1f) * 0.5f);
        barFillImage.color = color;

        shieldText.text = shield.ToString();
    }

    void UpdateLives()
    {
        int lives = Mathf.Max(gameManager.GetLives(), 0);
        if (lives != lastLives)
        {
            // Al principi de la partida no parpelleja, només quan canvia.
            if (lastLives >= 0)
                livesFlashUntil = Time.time + flashTime;
            lastLives = lives;
            livesText.text = "LIVES x" + lives;
        }
        livesText.color = FlashColor(livesFlashUntil, lives == 1 ? lowColor : Color.white);
    }

    void UpdateBombs()
    {
        int bombs = playerShooting != null ? playerShooting.GetBombs() : 0;
        if (bombs != lastBombs)
        {
            if (lastBombs >= 0)
                bombsFlashUntil = Time.time + flashTime;
            lastBombs = bombs;
            bombsText.text = "BOMBS x" + bombs;
        }
        // Sense bombes el text es torna gris, perquè es vegi que el clic dret no farà res.
        bombsText.color = FlashColor(bombsFlashUntil, bombs == 0 ? new Color(0.6f, 0.6f, 0.6f) : Color.white);
    }

    // Mentre dura el parpelleig el número és daurat, i després torna al seu color.
    Color FlashColor(float flashUntil, Color normal)
    {
        if (Time.time < flashUntil)
            return gold;
        return normal;
    }

    // Les parts de la barra s'estiren des de l'esquerra: l'amplada és la fracció d'escut.
    void SetBarWidth(RectTransform part, float fraction)
    {
        part.anchorMax = new Vector2(fraction, 1f);
    }

    // --- Funcions per crear els elements de la UI per codi ---

    // Un rectangle enganxat a la cantonada de dalt a l'esquerra del pare.
    RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    // Una part de la barra que omple el pare d'alt a baix i des de l'esquerra.
    RectTransform CreateBarPart(string name, RectTransform bar)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(bar, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    // Una Image sense sprite es dibuixa com un rectangle d'un sol color.
    Image CreateImage(GameObject obj, Color color)
    {
        Image image = obj.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;   // que no tapi els clics als botons
        return image;
    }

    TextMeshProUGUI CreateText(string name, string content, Vector2 position, Vector2 size,
                               float fontSize, Color color, TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(name, transform, position, size);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = alignment;
        text.color = color;
        text.textWrappingMode = TextWrappingModes.NoWrap;   // sempre en una sola línia
        text.raycastTarget = false;
        return text;
    }
}
