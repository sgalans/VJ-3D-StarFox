using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controla la partida: l'estat, les vides, els checkpoints i els fosos a negre.
public class GameManager : MonoBehaviour
{
    public enum GameState { Menu, Playing, Paused, Dying, GameOver, Victory }

    [Header("Partida")]
    public int lives = 3;

    // Metres del raïl de cada checkpoint. També són els punts de les tecles 0-3.
    public float[] checkpoints = { 0f, 1575f, 3175f, 5661f };

    [Header("Referències")]
    public RailMover railMover;
    public GameObject ship;
    public GameObject shipExplosion;
    public PlayerHealth playerHealth;
    public LevelSpawner levelSpawner;
    public Image fadeImage;              // imatge negra per als fosos
    public GameObject gameOverPanel;
    public GameObject reticle;

    [Header("Temps")]
    public float deathDelay = 1f;        // espera entre l'explosió i el fos
    public float fadeTime = 1f;
    public float victoryDelay = 3f;      // espera entre la mort del boss i el panell

    // Amb "Play again" es recarrega l'escena sense passar pel menú.
    // És static perquè no es perdi en recarregar l'escena.
    public static bool skipMenu = false;

    GameState state = GameState.Playing;
    MainMenu mainMenu;
    PauseMenu pauseMenu;
    bool startingGame = false;
    GameObject victoryPanel;
    bool restarting = false;
    float checkpointDistance = 0f;       // últim checkpoint per on hem passat
    CheckpointBanner checkpointBanner;

    void Start()
    {
        if (levelSpawner == null)
            levelSpawner = FindAnyObjectByType<LevelSpawner>();

        AudioManager.Create();
        SkyWalls.Create();

        // El cartell de checkpoint, el HUD i la pausa van al Canvas del fos, per sota de la imatge negra.
        Transform fadeTransform = fadeImage.transform;
        checkpointBanner = CheckpointBanner.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex());

        PlayerShooting shooting = ship.GetComponentInChildren<PlayerShooting>(true);
        HUD.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex(), this, playerHealth, shooting);

        // Es posa abans de copiar el panell, així el de victòria també apareix a poc a poc.
        PanelFade panelFade = gameOverPanel.AddComponent<PanelFade>();
        panelFade.title = gameOverPanel.transform.GetChild(0);

        gameOverPanel.SetActive(false);
        victoryPanel = CreateVictoryPanel();

        MenuUI.AddSounds(gameOverPanel.GetComponentInChildren<Button>(true));
        MenuUI.AddSounds(victoryPanel.GetComponentInChildren<Button>(true));

        // El botó "Main menu" es crea després de copiar el panell, perquè els
        // listeners afegits per codi no es copien.
        Button buttonTemplate = gameOverPanel.GetComponentInChildren<Button>(true);
        MenuUI.CreateButton(buttonTemplate, gameOverPanel.transform, "Main menu", new Vector2(0f, -140f), ReturnToMenu);
        MenuUI.CreateButton(buttonTemplate, victoryPanel.transform, "Main menu", new Vector2(0f, -140f), ReturnToMenu);

        pauseMenu = PauseMenu.Create(fadeTransform.parent, fadeTransform.GetSiblingIndex(), this, buttonTemplate);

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

        StartCoroutine(Fade(1f, 0f));
    }

    void Update()
    {
        // Esc: pausa o continuar. Si els Settings són oberts, primer els tanca.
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

        // Mirem si hem passat un checkpoint nou.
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

    // Amb el menú obert el raïl està aturat i la nau no es pot controlar.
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

    // Botó Play del menú principal.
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
        AudioManager.PlayMusic(Music.Level);

        yield return StartCoroutine(Fade(fadeImage.color.a, 1f));
        mainMenu.Close();
        // Dying mentre dura el fos, perquè no es pugui morir ni saltar de checkpoint.
        state = GameState.Dying;
        reticle.SetActive(true);
        Cursor.visible = false;
        SetPlayerControls(true);
        railMover.moving = true;

        yield return StartCoroutine(Fade(1f, 0f));
        state = GameState.Playing;
    }

    // Activa o desactiva els scripts de control de la nau.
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

    // Amb timeScale a 0 s'atura tot el que fa servir Time.deltaTime.
    void Pause()
    {
        state = GameState.Paused;
        Time.timeScale = 0f;
        pauseMenu.Show();
        AudioManager.Play(Sfx.UiPause);
        AudioManager.SetPaused(true);
        reticle.SetActive(false);
        Cursor.visible = true;
    }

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

    // Botó "Main menu" de la pausa, del game over i de la victòria.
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

    // Tecles de depuració 0-3, també les del teclat numèric.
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

    // La crida PlayerHealth quan l'escut arriba a 0.
    public void PlayerDestroyed()
    {
        if (state != GameState.Playing)
            return;

        state = GameState.Dying;
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        Instantiate(shipExplosion, ship.transform.position, Quaternion.identity);
        ship.SetActive(false);
        AudioManager.Play(Sfx.PlayerExplosion);
        ship.GetComponent<PlayerShooting>().ResetWeapons();   // es perd el laser upgrade
        railMover.moving = false;
        lives--;

        yield return new WaitForSeconds(deathDelay);

        // Pot ser que una bomba hagi matat el boss mentre la nau esclatava.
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

    // Salta a un punt del raïl amb un fos. La fan servir les tecles 0-3.
    public void ResetToDistance(float distance)
    {
        if (state != GameState.Playing)
            return;

        StartCoroutine(ResetSequence(distance));
    }

    IEnumerator ResetSequence(float distance)
    {
        state = GameState.Dying;
        railMover.moving = false;

        yield return StartCoroutine(Fade(0f, 1f));
        ResetLevel(distance);
        yield return StartCoroutine(Fade(1f, 0f));
        state = GameState.Playing;
    }

    // Posa la nau en aquest punt amb l'escut ple i torna a crear el nivell des d'aquí.
    void ResetLevel(float distance)
    {
        railMover.SetDistance(distance);
        railMover.moving = true;

        ship.transform.localPosition = Vector3.zero;
        ship.transform.localRotation = Quaternion.identity;
        ship.SetActive(true);
        playerHealth.ResetShield();

        // Si hem mort al boss, torna la música del nivell.
        AudioManager.PlayMusic(Music.Level);

        ClearProjectiles();
        levelSpawner.SpawnFrom(distance);

        // El checkpoint passa a ser l'últim que hi ha abans d'aquest punt.
        checkpointDistance = 0f;
        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (checkpoints[i] <= distance && checkpoints[i] > checkpointDistance)
                checkpointDistance = checkpoints[i];
        }
    }

    // Esborra els trets i els ítems que quedaven, perquè no ens toquin en reaparèixer.
    void ClearProjectiles()
    {
        DestroyAll(FindObjectsByType<Laser>());
        DestroyAll(FindObjectsByType<Bomb>());
        DestroyAll(FindObjectsByType<EnemyProjectile>());
        DestroyAll(FindObjectsByType<Pickup>());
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

        reticle.SetActive(false);
        Cursor.visible = true;
    }

    // La crida el Boss quan comença a morir.
    public void Victory()
    {
        if (state == GameState.Victory || state == GameState.GameOver)
            return;

        state = GameState.Victory;
        ClearProjectiles();
        AudioManager.StopMusic();
        StartCoroutine(VictorySequence());
    }

    IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(victoryDelay);

        victoryPanel.SetActive(true);
        AudioManager.PlayMusic(Music.Victory);

        // Traiem les armes perquè el clic al botó no dispari.
        reticle.SetActive(false);
        Cursor.visible = true;
        PlayerShooting shooting = ship.GetComponentInChildren<PlayerShooting>(true);
        if (shooting != null)
            shooting.enabled = false;
    }

    // El panell de victòria és una còpia del de game over amb un altre títol.
    GameObject CreateVictoryPanel()
    {
        GameObject panel = Instantiate(gameOverPanel, gameOverPanel.transform.parent);
        panel.name = "VictoryPanel";

        TextMeshProUGUI[] texts = panel.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].text == "GAME OVER")
            {
                texts[i].text = "VICTORY";
                texts[i].color = new Color(1f, 0.85f, 0.3f);   // daurat
            }
        }

        panel.SetActive(false);
        return panel;
    }

    // Botó "Play again" (OnClick a l'Inspector).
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

        RailMover.restartFromBeginning = true;
        skipMenu = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Canvia la transparència de la imatge negra. SmoothStep fa que comenci i acabi suau.
    IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        while (time < fadeTime)
        {
            time += Time.deltaTime;
            SetFadeAlpha(Mathf.SmoothStep(from, to, time / fadeTime));
            yield return null;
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
