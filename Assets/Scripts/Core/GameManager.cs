using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Porta l'estat de la partida: si som al menú principal, si s'està jugant, si està en
// pausa, si la nau s'acaba de destruir, si és game over o si s'ha guanyat. També guarda les vides i fa les transicions (fos a negre).
public class GameManager : MonoBehaviour
{
    public enum GameState { Menu, Playing, Paused, Dying, GameOver, Victory }

    [Header("Partida")]
    public int lives = 3;

    // Metres del raïl on hi ha cada checkpoint. En perdre una vida es reapareix
    // a l'últim per on ha passat la nau. Són els mateixos punts que les tecles 0–3.
    public float[] checkpoints = { 0f, 2110f, 4521f, 5661f };

    [Header("Referències")]
    public RailMover railMover;
    public GameObject ship;              // el PlayerShip
    public GameObject shipExplosion;     // partícules de quan la nau és destruïda
    public PlayerHealth playerHealth;
    public LevelSpawner levelSpawner;
    public Image fadeImage;              // imatge negra que tapa tota la pantalla
    public GameObject gameOverPanel;
    public GameObject reticle;

    [Header("Temps")]
    public float deathDelay = 1f;        // segons entre que la nau es destrueix i el fos
    public float fadeTime = 1f;          // durada de cada fos
    public float victoryDelay = 3f;      // segons entre derrotar el boss i el panell de victòria

    // El GameManager la posa a true abans de recarregar l'escena amb "Play again", perquè
    // la partida nova comenci directament sense passar pel menú. És static perquè
    // sobreviu a la recàrrega de l'escena, com RailMover.restartFromBeginning.
    public static bool skipMenu = false;

    GameState state = GameState.Playing;
    MainMenu mainMenu;                   // null si la partida ha començat sense menú
    PauseMenu pauseMenu;
    bool startingGame = false;           // perquè dos clics a Play no comencin la partida dues vegades
    GameObject victoryPanel;             // còpia del panell de game over amb un altre títol
    bool restarting = false;             // perquè dos clics seguits no recarreguin l'escena dues vegades
    float checkpointDistance = 0f;       // l'últim checkpoint per on ha passat la nau
    CheckpointBanner checkpointBanner;   // el cartell que avisa que hem passat un checkpoint

    void Start()
    {
        // Si no l'hem arrossegat a l'Inspector, el busquem a l'escena.
        if (levelSpawner == null)
            levelSpawner = FindAnyObjectByType<LevelSpawner>();

        // El primer de tot, perquè la resta ja pugui fer sonar efectes i música.
        AudioManager.Create();

        // El cel i les parets que amaguen els trams del nivell que encara han de venir.
        SkyWalls.Create();

        // El cartell va al Canvas del fos, just per sota de la imatge negra.
        Transform fadeTransform = fadeImage.transform;
        checkpointBanner = CheckpointBanner.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex());

        // El HUD també, per sota del fos. Les bombes les porta PlayerShooting, que és a la nau.
        PlayerShooting shooting = ship.GetComponentInChildren<PlayerShooting>(true);
        HUD.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex(), this, playerHealth, shooting);

        // El panell de game over apareix a poc a poc i amb el títol creixent. Ho posem abans
        // de copiar-lo, i així el de victòria també ho té. El títol n'és el primer fill.
        PanelFade panelFade = gameOverPanel.AddComponent<PanelFade>();
        panelFade.title = gameOverPanel.transform.GetChild(0);

        gameOverPanel.SetActive(false);
        victoryPanel = CreateVictoryPanel();

        // Els botons "Play again" són a l'escena i no els crea MenuUI: els posem els sons aquí.
        MenuUI.AddSounds(gameOverPanel.GetComponentInChildren<Button>(true));
        MenuUI.AddSounds(victoryPanel.GetComponentInChildren<Button>(true));

        // Botó "Main menu" sota el "Play again" de cada panell. Es crea després de copiar
        // el panell de victòria perquè les funcions afegides per codi a un botó no es copien.
        Button buttonTemplate = gameOverPanel.GetComponentInChildren<Button>(true);
        MenuUI.CreateButton(buttonTemplate, gameOverPanel.transform, "Main menu", new Vector2(0f, -140f), ReturnToMenu);
        MenuUI.CreateButton(buttonTemplate, victoryPanel.transform, "Main menu", new Vector2(0f, -140f), ReturnToMenu);

        // El menú de pausa també, amagat fins que es prem Esc.
        pauseMenu = PauseMenu.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex(), this, buttonTemplate);

        // En obrir el joc surt el menú principal, amb la seva música. Amb "Play again" ens
        // el saltem i ja sona la música del nivell.
        if (!skipMenu)
        {
            OpenMenu(fadeTransform, buttonTemplate);
            AudioManager.PlayMusic(Music.Menu);
        }
        else
        {
            AudioManager.PlayMusic(Music.Level);
        }
        skipMenu = false;

        // En començar la partida, la pantalla passa de negre a visible.
        StartCoroutine(Fade(1f, 0f));
    }

    void Update()
    {
        // Esc posa la partida en pausa, i si ja ho està, la torna a engegar. Si hi ha el
        // panell de Settings obert, primer torna als botons de la pausa.
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (state == GameState.Playing)
                Pause();
            else if (state == GameState.Paused && pauseMenu.IsSettingsOpen())
            {
                AudioManager.Play(Sfx.UiClick);
                pauseMenu.HideSettings();
            }
            else if (state == GameState.Paused)
            {
                AudioManager.Play(Sfx.UiPause);
                Resume();
            }
        }

        DebugJumpKeys();

        // Quan la nau passa per un checkpoint, aquest passa a ser el lloc on reapareixerà.
        // Només anem endavant: un checkpoint que ja hem passat no el perdem.
        float distance = railMover.GetDistance();
        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (distance >= checkpoints[i] && checkpoints[i] > checkpointDistance)
            {
                checkpointDistance = checkpoints[i];
                checkpointBanner.Show();
                AudioManager.Play(Sfx.Checkpoint);
            }
        }
    }

    // Mentre el menú és obert el raïl està aturat i la nau no es pot moure ni disparar.
    // La partida comença quan es prem Play (StartGame).
    void OpenMenu(Transform fadeTransform, Button buttonTemplate)
    {
        state = GameState.Menu;
        railMover.moving = false;
        SetPlayerControls(false);
        reticle.SetActive(false);
        Cursor.visible = true;

        mainMenu = MainMenu.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex(), this,
                                   buttonTemplate, ship.transform);
    }

    // El botó Play del menú principal la crida.
    public void StartGame()
    {
        if (state != GameState.Menu || startingGame)
            return;

        startingGame = true;
        StopAllCoroutines();   // per si encara s'estava fent el fos d'entrada
        StartCoroutine(StartGameSequence());
    }

    IEnumerator StartGameSequence()
    {
        // La música del menú baixa mentre puja la del nivell, durant el fos.
        AudioManager.PlayMusic(Music.Level);

        // Amb la pantalla en negre traiem el menú i tornem la càmera al seu lloc.
        yield return StartCoroutine(Fade(fadeImage.color.a, 1f));
        mainMenu.Close();
        // Mentre la pantalla torna a ser visible fem servir l'estat Dying, com en reaparèixer,
        // perquè el HUD ja surti però no es pugui morir ni saltar de checkpoint.
        state = GameState.Dying;
        reticle.SetActive(true);
        Cursor.visible = false;
        SetPlayerControls(true);
        railMover.moving = true;

        yield return StartCoroutine(Fade(1f, 0f));
        state = GameState.Playing;
    }

    // Activa o desactiva els scripts que llegeixen el teclat i el ratolí de la nau.
    void SetPlayerControls(bool active)
    {
        PlayerShip shipControl = ship.GetComponentInChildren<PlayerShip>(true);
        if (shipControl != null)
            shipControl.enabled = active;

        PlayerShooting shooting = ship.GetComponentInChildren<PlayerShooting>(true);
        if (shooting != null)
            shooting.enabled = active;

        BarrelRoll barrelRoll = ship.GetComponentInChildren<BarrelRoll>(true);
        if (barrelRoll != null)
            barrelRoll.enabled = active;
    }

    // Atura el temps del joc: tot el que es mou amb Time.deltaTime (raïl, enemics, trets)
    // i les esperes de les corrutines queden quiets fins que es torna a 1.
    // Els scripts de la nau no llegeixen el teclat ni el ratolí mentre timeScale és 0.
    void Pause()
    {
        state = GameState.Paused;
        Time.timeScale = 0f;
        pauseMenu.Show();
        AudioManager.Play(Sfx.UiPause);
        AudioManager.SetPaused(true);   // la música baixa
        reticle.SetActive(false);
        Cursor.visible = true;
    }

    // El botó Resume del menú de pausa, i també Esc, la criden.
    public void Resume()
    {
        if (state != GameState.Paused)
            return;

        pauseMenu.Hide();
        AudioManager.SetPaused(false);
        reticle.SetActive(true);
        Cursor.visible = false;
        Time.timeScale = 1f;
        state = GameState.Playing;
    }

    // El botó Main menu del menú de pausa i dels panells de game over i de victòria la crida:
    // torna a carregar l'escena, i com que skipMenu queda a false, surt el menú principal.
    public void ReturnToMenu()
    {
        if (restarting)
            return;
        if (state != GameState.Paused && state != GameState.GameOver && state != GameState.Victory)
            return;

        restarting = true;
        Time.timeScale = 1f;   // si no, el fos no avançaria
        state = GameState.Dying;
        AudioManager.StopMusic();
        StartCoroutine(ReturnToMenuSequence());
    }

    IEnumerator ReturnToMenuSequence()
    {
        yield return StartCoroutine(Fade(0f, 1f));

        RailMover.restartFromBeginning = true;
        skipMenu = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Tecles de depuració: 0, 1, 2 i 3 porten la nau al checkpoint corresponent
    // (0 = inici del nivell, 3 = just abans del boss). Funcionen amb els números de
    // dalt del teclat i amb els del teclat numèric. ResetToDistance ja s'encarrega
    // de no fer res si hi ha un fos en marxa, si és game over o si s'ha guanyat.
    void DebugJumpKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        Key[] digitKeys = { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3 };
        Key[] numpadKeys = { Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3 };

        for (int i = 0; i < digitKeys.Length && i < checkpoints.Length; i++)
        {
            if (keyboard[digitKeys[i]].wasPressedThisFrame || keyboard[numpadKeys[i]].wasPressedThisFrame)
            {
                ResetToDistance(checkpoints[i]);
                return;
            }
        }
    }

    // PlayerHealth la crida quan l'escut arriba a 0.
    public void PlayerDestroyed()
    {
        // Si ja estem morint o és game over, no fem res (evita morir dues vegades).
        if (state != GameState.Playing)
            return;

        state = GameState.Dying;
        StartCoroutine(DeathSequence());
    }

    // Corrutina: es pot aturar amb yield i continuar més tard sense bloquejar el joc.
    IEnumerator DeathSequence()
    {
        // La nau esclata i el raïl s'atura.
        Instantiate(shipExplosion, ship.transform.position, Quaternion.identity);
        ship.SetActive(false);
        AudioManager.Play(Sfx.PlayerExplosion);
        ship.GetComponent<PlayerShooting>().ResetWeapons();   // en morir es perden les millores
        railMover.moving = false;
        lives--;

        yield return new WaitForSeconds(deathDelay);

        // Si mentre la nau esclatava el boss ha mort (per exemple, per una bomba que
        // ja volava), la partida està guanyada: no reapareixem ni fem game over.
        if (state == GameState.Victory)
            yield break;

        if (lives > 0)
        {
            yield return StartCoroutine(Fade(0f, 1f));
            ResetLevel(checkpointDistance);
            yield return StartCoroutine(Fade(1f, 0f));
            state = GameState.Playing;
        }
        else
        {
            ShowGameOver();
        }
    }

    // Porta la partida a un punt del raïl amb un fos a negre, i el nivell es torna
    // a crear a partir d'allà. La fan servir les tecles de depuració 0–3 (DebugJumpKeys).
    public void ResetToDistance(float distance)
    {
        // Si ja hi ha un fos en marxa (una mort o un altre salt) o és game over, no fem res.
        if (state != GameState.Playing)
            return;

        StartCoroutine(ResetSequence(distance));
    }

    IEnumerator ResetSequence(float distance)
    {
        // Mentre dura el fos fem servir l'estat Dying, perquè la nau no pugui
        // morir ni es pugui començar un altre salt alhora.
        state = GameState.Dying;
        railMover.moving = false;

        yield return StartCoroutine(Fade(0f, 1f));
        ResetLevel(distance);
        yield return StartCoroutine(Fade(1f, 0f));
        state = GameState.Playing;
    }

    // Deixa la partida com si la nau acabés d'arribar a aquest punt del raïl: la nau
    // al centre i amb l'escut ple, sense trets pel mig i amb el nivell tornat a crear
    // d'aquí endavant. Es fa amb la pantalla en negre perquè no es vegi el canvi.
    void ResetLevel(float distance)
    {
        railMover.SetDistance(distance);
        railMover.moving = true;

        ship.transform.localPosition = Vector3.zero;
        ship.transform.localRotation = Quaternion.identity;
        ship.SetActive(true);
        playerHealth.ResetShield();

        // Si hem mort durant el combat final, torna la música del nivell. Quan la nau
        // torni a arribar al boss, ell mateix posarà la seva.
        AudioManager.PlayMusic(Music.Level);

        ClearProjectiles();
        levelSpawner.SpawnFrom(distance);

        // Si hem saltat enrere, el checkpoint també torna enrere: és l'últim que hi ha
        // abans d'on som. Si hem saltat endavant, Update ja l'avançarà.
        checkpointDistance = 0f;
        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (checkpoints[i] <= distance && checkpoints[i] > checkpointDistance)
                checkpointDistance = checkpoints[i];
        }
    }

    // Esborra tots els trets que encara volen, els nostres i els dels enemics,
    // perquè en reaparèixer no ens toqui un tret que venia d'abans.
    // També els ítems que no hem recollit, perquè els enemics els tornaran a deixar.
    void ClearProjectiles()
    {
        DestroyAll(FindObjectsByType<Laser>(FindObjectsSortMode.None));
        DestroyAll(FindObjectsByType<Bomb>(FindObjectsSortMode.None));
        DestroyAll(FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None));
        DestroyAll(FindObjectsByType<Pickup>(FindObjectsSortMode.None));
    }

    void DestroyAll(MonoBehaviour[] objects)
    {
        for (int i = 0; i < objects.Length; i++)
            Destroy(objects[i].gameObject);
    }

    void ShowGameOver()
    {
        state = GameState.GameOver;
        gameOverPanel.SetActive(true);
        AudioManager.PlayMusic(Music.GameOver);

        // Amaguem la retícula i tornem a mostrar el cursor per poder clicar el botó.
        reticle.SetActive(false);
        Cursor.visible = true;
    }

    // El Boss la crida quan comença a morir. A partir d'aquí la nau ja no pot perdre
    // vides, i quan el boss ha acabat de desaparèixer surt el panell de victòria.
    public void Victory()
    {
        if (state == GameState.Victory || state == GameState.GameOver)
            return;

        state = GameState.Victory;
        ClearProjectiles();
        AudioManager.StopMusic();   // la música del boss s'apaga mentre explota
        StartCoroutine(VictorySequence());
    }

    IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(victoryDelay);

        victoryPanel.SetActive(true);
        AudioManager.PlayMusic(Music.Victory);

        // Com al game over: fora retícula i cursor visible per poder clicar el botó.
        // També traiem les armes, perquè el clic al botó no dispari un làser.
        reticle.SetActive(false);
        Cursor.visible = true;
        PlayerShooting shooting = ship.GetComponentInChildren<PlayerShooting>(true);
        if (shooting != null)
            shooting.enabled = false;
    }

    // El panell de victòria és una còpia del de game over, amb el mateix fons i el mateix
    // botó "Play again" (que ja crida RestartGame), però amb un altre títol. Així no cal
    // tocar l'escena i els dos panells sempre tenen el mateix estil.
    GameObject CreateVictoryPanel()
    {
        GameObject panel = Instantiate(gameOverPanel, gameOverPanel.transform.parent);
        panel.name = "VictoryPanel";

        // Busquem el text del títol i el canviem. El del botó el deixem igual.
        TextMeshProUGUI[] texts = panel.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].text == "GAME OVER")
            {
                texts[i].text = "VICTORY";
                texts[i].color = new Color(1f, 0.85f, 0.3f);   // daurat, com el cartell de checkpoint
            }
        }

        panel.SetActive(false);
        return panel;
    }

    // La crida el botó "Play again" dels panells de game over i de victòria (OnClick a l'Inspector).
    public void RestartGame()
    {
        if (restarting)
            return;

        restarting = true;
        AudioManager.StopMusic();
        StartCoroutine(RestartSequence());
    }

    IEnumerator RestartSequence()
    {
        yield return StartCoroutine(Fade(0f, 1f));

        // Tornar a carregar l'escena ho deixa tot com al principi. La nau també torna
        // als 0 m, encara que el RailMover tingui un startDistance per fer proves,
        // i no tornem a passar pel menú principal.
        RailMover.restartFromBeginning = true;
        skipMenu = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Canvia la transparència de la imatge negra de "from" a "to" en fadeTime segons.
    // SmoothStep fa que comenci i acabi a poc a poc, més suau que un canvi lineal.
    IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        while (time < fadeTime)
        {
            time += Time.deltaTime;
            SetFadeAlpha(Mathf.SmoothStep(from, to, time / fadeTime));
            yield return null;   // esperem al fotograma següent
        }
        SetFadeAlpha(to);
    }

    void SetFadeAlpha(float alpha)
    {
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }

    // Per al HUD.
    public int GetLives()
    {
        return lives;
    }

    public float GetCheckpoint()
    {
        return checkpointDistance;
    }

    public GameState GetState()
    {
        return state;
    }
}
