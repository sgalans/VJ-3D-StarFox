using UnityEngine;
using UnityEngine.InputSystem;

// Armes de la nau. Clic esquerre làsers, clic dret bombes.
// El làser té tres nivells: un tret alternant els fars, dos trets i dos trets més forts.
public class PlayerShooting : MonoBehaviour
{
    public Transform firePoint;      // d'on surten les bombes
    public PlayerShip ship;

    [Header("Làsers")]
    public GameObject laserPrefab;
    public GameObject strongLaserPrefab;
    public Transform leftHeadlight;
    public Transform rightHeadlight;
    public float fireRate = 0.15f;

    [Header("Bombes")]
    public GameObject bombPrefab;
    public int bombs = 3;
    public int respawnBombs = 3;
    public int maxBombs = 4;

    float nextFireTime = 0f;
    int laserLevel = 0;
    bool leftTurn = true;            // de quin far surt el pròxim tret

    void Update()
    {
        // En pausa no fem cas del teclat ni del ratolí.
        if (Time.timeScale == 0f)
            return;

        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        if (mouse.leftButton.isPressed && Time.time >= nextFireTime)
        {
            FireLaser();
            nextFireTime = Time.time + fireRate;
        }

        // Cada clic llança una sola bomba.
        if (mouse.rightButton.wasPressedThisFrame && bombs > 0)
        {
            FireBomb();
        }
    }

    Quaternion GetAimRotation(Vector3 from)
    {
        Vector3 direction = ship.GetAimPoint() - from;
        return Quaternion.LookRotation(direction);
    }

    void FireLaser()
    {
        if (laserLevel == 2)
            AudioManager.Play(Sfx.LaserShotStrong);
        else
            AudioManager.Play(Sfx.LaserShot);

        if (laserLevel == 0)
        {
            if (leftTurn)
                FireFrom(leftHeadlight, laserPrefab);
            else
                FireFrom(rightHeadlight, laserPrefab);
            leftTurn = !leftTurn;
        }
        else if (laserLevel == 1)
        {
            FireFrom(leftHeadlight, laserPrefab);
            FireFrom(rightHeadlight, laserPrefab);
        }
        else
        {
            FireFrom(leftHeadlight, strongLaserPrefab);
            FireFrom(rightHeadlight, strongLaserPrefab);
        }
    }

    void FireFrom(Transform headlight, GameObject prefab)
    {
        // No és fill de la nau perquè vagi recte pel seu compte.
        Instantiate(prefab, headlight.position, GetAimRotation(headlight.position));
    }

    // La crida l'ítem Laser upgrade.
    public void UpgradeLaser()
    {
        if (laserLevel < 2)
            laserLevel++;
    }

    public void AddBomb()
    {
        if (bombs < maxBombs)
            bombs++;
    }

    // En morir es perden les millores i les bombes tornen a ser les inicials.
    public void ResetWeapons()
    {
        laserLevel = 0;
        bombs = respawnBombs;
    }

    void FireBomb()
    {
        GameObject bombObject = Instantiate(bombPrefab, firePoint.position, GetAimRotation(firePoint.position));

        // La bomba explota en arribar al punt apuntat.
        Bomb bomb = bombObject.GetComponent<Bomb>();
        bomb.maxDistance = Vector3.Distance(firePoint.position, ship.GetAimPoint());
        AudioManager.Play(Sfx.BombLaunch);

        bombs--;
    }

    public int GetBombs()
    {
        return bombs;
    }
}
