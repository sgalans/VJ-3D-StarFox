using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Porta l'estat de la partida: si s'està jugant, si la nau s'acaba de destruir
// o si és game over. També guarda les vides i fa les transicions (fos a negre).
public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Dying, GameOver }

    [Header("Partida")]
    public int lives = 3;
    public float respawnDistance = 0f;   // metres del raïl on reapareix la nau (més endavant, l'últim checkpoint)

    [Header("Referències")]
    public RailMover railMover;
    public GameObject ship;              // el PlayerShip
    public PlayerHealth playerHealth;
    public Image fadeImage;              // imatge negra que tapa tota la pantalla
    public GameObject gameOverPanel;
    public GameObject reticle;

    [Header("Temps")]
    public float deathDelay = 1f;        // segons entre que la nau es destrueix i el fos
    public float fadeTime = 1f;          // durada de cada fos

    GameState state = GameState.Playing;

    void Start()
    {
        gameOverPanel.SetActive(false);

        // En començar la partida, la pantalla passa de negre a visible.
        StartCoroutine(Fade(1f, 0f));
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
        // La nau desapareix i el raïl s'atura.
        // Més endavant aquí hi posarem l'explosió i el so.
        ship.SetActive(false);
        railMover.moving = false;
        lives--;
        Debug.Log("Vida perduda. Vides: " + lives);   // provisional, fins que fem el HUD

        yield return new WaitForSeconds(deathDelay);

        if (lives > 0)
        {
            yield return StartCoroutine(Fade(0f, 1f));
            Respawn();
            yield return StartCoroutine(Fade(1f, 0f));
            state = GameState.Playing;
        }
        else
        {
            ShowGameOver();
        }
    }

    // Torna a posar la nau al raïl, al centre i amb l'escut ple.
    void Respawn()
    {
        railMover.SetDistance(respawnDistance);
        railMover.moving = true;

        ship.transform.localPosition = Vector3.zero;
        ship.transform.localRotation = Quaternion.identity;
        ship.SetActive(true);
        playerHealth.ResetShield();
    }

    void ShowGameOver()
    {
        state = GameState.GameOver;
        gameOverPanel.SetActive(true);

        // Amaguem la retícula i tornem a mostrar el cursor per poder clicar el botó.
        reticle.SetActive(false);
        Cursor.visible = true;
    }

    // La crida el botó "Tornar a començar" del panell de game over (OnClick a l'Inspector).
    public void RestartGame()
    {
        StartCoroutine(RestartSequence());
    }

    IEnumerator RestartSequence()
    {
        yield return StartCoroutine(Fade(0f, 1f));

        // Tornar a carregar l'escena ho deixa tot com al principi.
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

    public GameState GetState()
    {
        return state;
    }
}
