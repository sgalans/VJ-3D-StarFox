using UnityEngine;
using UnityEngine.InputSystem;

// Armes de la nau. Clic esquerre: làsers (mantenint el botó premut, en dispara un
// cada fireRate segons). Clic dret: bombes, mentre en quedin.
// Els làsers surten dels fars i les bombes del morro, sempre cap al punt apuntat.
// El làser té tres nivells, que pugen amb l'ítem Laser upgrade:
//   0. Un tret, que surt una vegada de cada far.
//   1. Dos trets alhora, un per far.
//   2. Dos trets alhora i més potents.
public class PlayerShooting : MonoBehaviour
{
    public Transform firePoint;      // punt buit al morro de la nau, d'on surten les bombes
    public PlayerShip ship;          // per saber cap on apunta

    [Header("Làsers")]
    public GameObject laserPrefab;
    public GameObject strongLaserPrefab;   // el del nivell 2
    public Transform leftHeadlight;
    public Transform rightHeadlight;
    public float fireRate = 0.15f;   // segons entre tret i tret

    [Header("Bombes")]
    public GameObject bombPrefab;
    public int bombs = 3;            // bombes que queden
    public int respawnBombs = 3;     // bombes que té en reaparèixer
    public int maxBombs = 4;

    float nextFireTime = 0f;         // moment a partir del qual es pot tornar a disparar
    int laserLevel = 0;
    bool leftTurn = true;            // al nivell 0, de quin far surt el pròxim tret

    void Update()
    {
        // En pausa (timeScale 0) no fem cas del teclat ni del ratolí.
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

        // wasPressedThisFrame: només el fotograma en què es prem, així cada clic
        // llança una sola bomba encara que es mantingui el botó.
        if (mouse.rightButton.wasPressedThisFrame && bombs > 0)
        {
            FireBomb();
        }
    }

    // Rotació que mira des d'un punt de la nau cap al punt on apunta el ratolí.
    Quaternion GetAimRotation(Vector3 from)
    {
        Vector3 direction = ship.GetAimPoint() - from;
        return Quaternion.LookRotation(direction);
    }

    void FireLaser()
    {
        // Un sol so encara que surtin dos trets alhora.
        if (laserLevel == 2)
            AudioManager.Play(Sfx.LaserShotStrong);
        else
            AudioManager.Play(Sfx.LaserShot);

        if (laserLevel == 0)
        {
            // Un sol tret, alternant els fars.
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
        // No el fem fill de la nau: un cop disparat, ha d'anar recte pel seu compte.
        Instantiate(prefab, headlight.position, GetAimRotation(headlight.position));
    }

    // La crida l'ítem Laser upgrade. Si ja és al màxim, no passa res.
    public void UpgradeLaser()
    {
        if (laserLevel < 2)
            laserLevel++;
        Debug.Log("Nivell del làser: " + laserLevel);   // provisional, fins que fem el HUD
    }

    // La crida l'ítem de bomba extra.
    public void AddBomb()
    {
        if (bombs < maxBombs)
            bombs++;
        Debug.Log("Bombes: " + bombs);   // provisional, fins que fem el HUD
    }

    // La crida el GameManager quan la nau és destruïda. Es perden les millores del làser
    // i les bombes tornen a ser les del principi, tant si en quedaven més com menys.
    public void ResetWeapons()
    {
        laserLevel = 0;
        bombs = respawnBombs;
    }

    void FireBomb()
    {
        GameObject bombObject = Instantiate(bombPrefab, firePoint.position, GetAimRotation(firePoint.position));

        // La bomba explota en arribar al punt apuntat, per això li diem a quina distància és.
        Bomb bomb = bombObject.GetComponent<Bomb>();
        bomb.maxDistance = Vector3.Distance(firePoint.position, ship.GetAimPoint());
        AudioManager.Play(Sfx.BombLaunch);

        bombs--;
    }

    // Per al HUD.
    public int GetBombs()
    {
        return bombs;
    }
}
