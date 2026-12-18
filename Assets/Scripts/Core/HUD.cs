using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD de la partida: escut, barrel roll, vides i bombes.
// Les icones són models 3D que dibuixa HUDModels.
// El crea el GameManager en començar la partida.
public class HUD : MonoBehaviour
{
    public float barSpeed = 3f;
    public float trailDelay = 0.4f;      // temps que la part blanca es queda quieta
    public float trailSpeed = 0.6f;
    public float flashTime = 0.3f;

    // Mides en píxels.
    const float margin = 20f;
    const float iconSize = 32f;
    const float barWidth = 150f;
    const float barHeight = 10f;
    const float rollBarHeight = 5f;
    const float rollBarGap = 4f;
    const float rowGap = 8f;
    const float numberSize = 20f;

    // Colors de la barra.
    static readonly Color fullColor = new Color(0.3f, 0.85f, 1f);
    static readonly Color lowColor = new Color(1f, 0.25f, 0.2f);
    static readonly Color trailColor = new Color(1f, 1f, 1f, 0.85f);
    static readonly Color gold = new Color(1f, 0.85f, 0.3f);
    static readonly Color emptyColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);

    GameManager gameManager;
    PlayerHealth playerHealth;
    PlayerShooting playerShooting;
    BarrelRoll barrelRoll;

    RectTransform barFill;
    RectTransform barTrail;              // part blanca, el mal que acabem de rebre
    Image barFillImage;
    RectTransform rollFill;
    Image rollFillImage;
    HUDModels models;
    RawImage shieldIcon;
    RawImage livesIcon;
    RawImage bombsIcon;
    TextMeshProUGUI livesText;
    TextMeshProUGUI bombsText;

    float shownShield = 1f;              // de 0 a 1
    float shownTrail = 1f;
    float trailWaitUntil = 0f;
    int lastLives = -1;
    int lastBombs = -1;
    float livesFlashUntil = 0f;
    float bombsFlashUntil = 0f;

    // Va just per sota de la imatge del fos, perquè el fos també el tapi.
    public static HUD Create(Transform parent, int siblingIndex, GameManager gameManager,
                             PlayerHealth playerHealth, PlayerShooting playerShooting)
    {
        GameObject root = new GameObject("HUD", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        root.transform.SetSiblingIndex(siblingIndex);

        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        HUD hud = root.AddComponent<HUD>();
        hud.gameManager = gameManager;
        hud.playerHealth = playerHealth;
        hud.playerShooting = playerShooting;
        hud.barrelRoll = playerHealth.GetComponent<BarrelRoll>();
        hud.Build();
        return hud;
    }

    void Build()
    {
        models = HUDModels.Create();

        // Fila de dalt: escut i barra.
        float row1 = -margin;
        shieldIcon = CreateIcon("ShieldIcon", HUDModels.Shield, new Vector2(margin, row1));

        float barX = margin + iconSize + 6f;
        float barY = row1 - (iconSize - barHeight) / 2f;
        RectTransform barBack = CreateRect("ShieldBar", transform, new Vector2(barX, barY),
                                           new Vector2(barWidth, barHeight));
        CreateImage(barBack.gameObject, new Color(0f, 0f, 0f, 0.6f));

        barTrail = CreateBarPart("Trail", barBack);
        CreateImage(barTrail.gameObject, trailColor);

        barFill = CreateBarPart("Fill", barBack);
        barFillImage = CreateImage(barFill.gameObject, fullColor);

        float rollY = barY - barHeight - rollBarGap;
        RectTransform rollBack = CreateRect("RollBar", transform, new Vector2(barX, rollY),
                                            new Vector2(barWidth, rollBarHeight));
        CreateImage(rollBack.gameObject, new Color(0f, 0f, 0f, 0.6f));

        rollFill = CreateBarPart("Fill", rollBack);
        rollFillImage = CreateImage(rollFill.gameObject, gold);

        // Fila de sota: vides i bombes.
        float row2 = row1 - iconSize - rowGap;
        livesIcon = CreateIcon("LivesIcon", HUDModels.Life, new Vector2(margin, row2));
        livesText = CreateNumber("LivesValue", new Vector2(margin + iconSize + 4f, row2));

        float bombsX = margin + 90f;
        bombsIcon = CreateIcon("BombsIcon", HUDModels.Bomb, new Vector2(bombsX, row2));
        bombsText = CreateNumber("BombsValue", new Vector2(bombsX + iconSize + 4f, row2));
    }

    void Update()
    {
        // Al menú i al game over no es mostra. Amaguem els fills i no aquest objecte
        // perquè l'Update es continuï cridant.
        GameManager.GameState state = gameManager.GetState();
        bool visible = state != GameManager.GameState.GameOver && state != GameManager.GameState.Menu;
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(visible);
        if (!visible)
            return;

        UpdateShield();
        UpdateRoll();
        UpdateLives();
        UpdateBombs();
    }

    void UpdateShield()
    {
        float target = Mathf.Clamp01((float)playerHealth.GetShield() / playerHealth.maxShield);

        // La part blanca es queda un moment per veure quant mal ha fet el cop.
        if (target < shownShield)
            trailWaitUntil = Time.time + trailDelay;

        shownShield = Mathf.MoveTowards(shownShield, target, barSpeed * Time.deltaTime);
        if (shownTrail < shownShield)
            shownTrail = shownShield;
        else if (Time.time >= trailWaitUntil)
            shownTrail = Mathf.MoveTowards(shownTrail, shownShield, trailSpeed * Time.deltaTime);

        SetBarWidth(barFill, shownShield);
        SetBarWidth(barTrail, shownTrail);

        // De blau a vermell segons l'escut. Per sota del 25 % parpelleja.
        Color color = Color.Lerp(lowColor, fullColor, shownShield);
        Color iconColor = Color.white;
        if (shownShield < 0.25f && shownShield > 0f)
        {
            float blink = Mathf.PingPong(Time.time * 4f, 1f);
            color = Color.Lerp(color, Color.white, blink * 0.5f);
            iconColor = Color.Lerp(Color.white, lowColor, blink);
        }
        barFillImage.color = color;
        shieldIcon.color = iconColor;
    }

    // Grisa mentre s'espera i daurada quan ja es pot girar.
    void UpdateRoll()
    {
        float charge = barrelRoll.GetCharge();
        SetBarWidth(rollFill, charge);

        if (charge < 1f)
            rollFillImage.color = emptyColor;
        else
            rollFillImage.color = gold;
    }

    void UpdateLives()
    {
        int lives = Mathf.Max(gameManager.GetLives(), 0);
        if (lives != lastLives)
        {
            if (lastLives >= 0)
                livesFlashUntil = Time.time + flashTime;
            lastLives = lives;
            livesText.text = "x" + lives;
        }
        SetColor(livesIcon, livesText, FlashColor(livesFlashUntil, lives == 1 ? lowColor : Color.white));
    }

    void UpdateBombs()
    {
        int bombs = playerShooting != null ? playerShooting.GetBombs() : 0;
        if (bombs != lastBombs)
        {
            if (lastBombs >= 0)
                bombsFlashUntil = Time.time + flashTime;
            lastBombs = bombs;
            bombsText.text = "x" + bombs;
        }
        // Gris sense bombes.
        SetColor(bombsIcon, bombsText, FlashColor(bombsFlashUntil, bombs == 0 ? emptyColor : Color.white));
    }

    Color FlashColor(float flashUntil, Color normal)
    {
        if (Time.time < flashUntil)
            return gold;
        return normal;
    }

    void SetColor(RawImage icon, TextMeshProUGUI text, Color color)
    {
        icon.color = color;
        text.color = color;
    }

    void SetBarWidth(RectTransform part, float fraction)
    {
        part.anchorMax = new Vector2(fraction, 1f);
    }

    // Funcions per crear la UI per codi

    // Una RawImage amb el tros de la textura de HUDModels on hi ha el model.
    RawImage CreateIcon(string name, int slot, Vector2 position)
    {
        RectTransform rect = CreateRect(name, transform, position, new Vector2(iconSize, iconSize));
        RawImage image = rect.gameObject.AddComponent<RawImage>();
        image.texture = models.Texture;
        image.uvRect = models.GetSlot(slot);
        image.raycastTarget = false;
        return image;
    }

    TextMeshProUGUI CreateNumber(string name, Vector2 position)
    {
        RectTransform rect = CreateRect(name, transform, position, new Vector2(50f, iconSize));
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = numberSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }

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

    // Una Image sense sprite és un rectangle d'un sol color.
    Image CreateImage(GameObject obj, Color color)
    {
        Image image = obj.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;   // que no tapi els clics
        return image;
    }

    void OnDestroy()
    {
        if (models != null)
            Destroy(models.gameObject);
    }
}
