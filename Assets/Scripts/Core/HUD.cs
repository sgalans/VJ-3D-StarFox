using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD de la partida, a la cantonada de dalt a l'esquerra: un escut amb la barra al costat,
// una barra més fina que diu quan es pot tornar a fer el barrel roll i, a sota, la vida i la bomba, cadascuna amb el seu número. Les icones són models 3D
// que giren endavant i enrere (els dibuixa HUDModels).
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el cartell de checkpoint.
// Cada fotograma llegeix els valors de PlayerHealth, GameManager i PlayerShooting.
public class HUD : MonoBehaviour
{
    public float barSpeed = 3f;          // com de ràpid la barra arriba al valor nou (per segon)
    public float trailDelay = 0.4f;      // segons que la part perduda es queda quieta abans de buidar-se
    public float trailSpeed = 0.6f;      // com de ràpid es buida la part perduda (fracció per segon)
    public float flashTime = 0.3f;       // durada del parpelleig d'una icona quan canvia

    // Mides en píxels de pantalla.
    const float margin = 20f;            // distància a les vores de la pantalla
    const float iconSize = 32f;
    const float barWidth = 150f;
    const float barHeight = 10f;
    const float rollBarHeight = 5f;      // la del barrel roll, més fina que la de l'escut
    const float rollBarGap = 4f;         // espai entre les dues barres
    const float rowGap = 8f;             // espai entre la fila de l'escut i la de vides i bombes
    const float numberSize = 20f;        // mida de la lletra dels números

    // Colors de la barra segons quant escut queda.
    static readonly Color fullColor = new Color(0.3f, 0.85f, 1f);    // blau clar, com un escut màgic
    static readonly Color lowColor = new Color(1f, 0.25f, 0.2f);     // vermell quan queda poc
    static readonly Color trailColor = new Color(1f, 1f, 1f, 0.85f); // blanc: el mal que acabem de rebre
    static readonly Color gold = new Color(1f, 0.85f, 0.3f);         // daurat, com el cartell de checkpoint
    static readonly Color emptyColor = new Color(0.6f, 0.6f, 0.6f, 0.6f); // gris: no en queda cap

    GameManager gameManager;
    PlayerHealth playerHealth;
    PlayerShooting playerShooting;
    BarrelRoll barrelRoll;

    RectTransform barFill;               // part de la barra que mostra l'escut que queda
    RectTransform barTrail;              // part blanca darrere que mostra l'escut que s'acaba de perdre
    Image barFillImage;
    RectTransform rollFill;              // part de l'espera del barrel roll que ja ha passat
    Image rollFillImage;
    HUDModels models;
    RawImage shieldIcon;
    RawImage livesIcon;
    RawImage bombsIcon;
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
        hud.barrelRoll = playerHealth.GetComponent<BarrelRoll>();   // és a la mateixa nau
        hud.Build();
        return hud;
    }

    void Build()
    {
        models = HUDModels.Create();

        // Fila de dalt: icona de l'escut i, al costat, la barra centrada amb la icona.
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

        // Just a sota, la barra del barrel roll.
        float rollY = barY - barHeight - rollBarGap;
        RectTransform rollBack = CreateRect("RollBar", transform, new Vector2(barX, rollY),
                                            new Vector2(barWidth, rollBarHeight));
        CreateImage(rollBack.gameObject, new Color(0f, 0f, 0f, 0.6f));

        rollFill = CreateBarPart("Fill", rollBack);
        rollFillImage = CreateImage(rollFill.gameObject, gold);

        // Fila de sota: icona de vides amb el número i icona de bombes amb el número.
        float row2 = row1 - iconSize - rowGap;
        livesIcon = CreateIcon("LivesIcon", HUDModels.Life, new Vector2(margin, row2));
        livesText = CreateNumber("LivesValue", new Vector2(margin + iconSize + 4f, row2));

        float bombsX = margin + 90f;
        bombsIcon = CreateIcon("BombsIcon", HUDModels.Bomb, new Vector2(bombsX, row2));
        bombsText = CreateNumber("BombsValue", new Vector2(bombsX + iconSize + 4f, row2));
    }

    void Update()
    {
        // En el game over el panell ja ho diu tot, i al menú principal encara no juguem:
        // amaguem el HUD perquè no hi faci nosa. Ho fem amagant els fills i no aquest
        // objecte, perquè l'Update es continuï cridant.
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
        // Quan parpelleja, el model de l'escut també es torna vermell.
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

    // La barra es buida en girar i s'omple durant l'espera. És grisa mentre no es pot girar
    // i daurada quan ja es pot.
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
            // Al principi de la partida no parpelleja, només quan canvia.
            if (lastLives >= 0)
                livesFlashUntil = Time.time + flashTime;
            lastLives = lives;
            livesText.text = "x" + lives;
        }
        // Vermell quan només queda una vida.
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
        // Gris sense bombes, perquè es vegi que el clic dret no farà res.
        SetColor(bombsIcon, bombsText, FlashColor(bombsFlashUntil, bombs == 0 ? emptyColor : Color.white));
    }

    // Mentre dura el parpelleig la icona és daurada, i després torna al seu color.
    Color FlashColor(float flashUntil, Color normal)
    {
        if (Time.time < flashUntil)
            return gold;
        return normal;
    }

    // El color de la RawImage es multiplica pel del model: blanc el deixa igual.
    void SetColor(RawImage icon, TextMeshProUGUI text, Color color)
    {
        icon.color = color;
        text.color = color;
    }

    // Les parts de la barra s'estiren des de l'esquerra: l'amplada és la fracció d'escut.
    void SetBarWidth(RectTransform part, float fraction)
    {
        part.anchorMax = new Vector2(fraction, 1f);
    }

    // --- Funcions per crear els elements de la UI per codi ---

    // Una RawImage que mostra el tros de la textura de HUDModels on hi ha aquest model.
    RawImage CreateIcon(string name, int slot, Vector2 position)
    {
        RectTransform rect = CreateRect(name, transform, position, new Vector2(iconSize, iconSize));
        RawImage image = rect.gameObject.AddComponent<RawImage>();
        image.texture = models.Texture;
        image.uvRect = models.GetSlot(slot);
        image.raycastTarget = false;
        return image;
    }

    // Número al costat d'una icona, centrat verticalment amb ella.
    TextMeshProUGUI CreateNumber(string name, Vector2 position)
    {
        RectTransform rect = CreateRect(name, transform, position, new Vector2(50f, iconSize));
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = numberSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.NoWrap;   // sempre en una sola línia
        text.raycastTarget = false;
        return text;
    }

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

    void OnDestroy()
    {
        if (models != null)
            Destroy(models.gameObject);
    }
}
