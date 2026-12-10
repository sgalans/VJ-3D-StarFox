using UnityEngine;
using UnityEngine.InputSystem;

// Armes de la nau. Clic esquerre: làsers (mantenint el botó premut, en dispara un
// cada fireRate segons). Clic dret: bombes, mentre en quedin.
// Tots els trets surten del morro de la nau cap al punt apuntat.
public class PlayerShooting : MonoBehaviour
{
    public Transform firePoint;      // punt buit al morro de la nau, d'on surten els trets
    public PlayerShip ship;          // per saber cap on apunta

    [Header("Làsers")]
    public GameObject laserPrefab;
    public float fireRate = 0.15f;   // segons entre tret i tret

    [Header("Bombes")]
    public GameObject bombPrefab;
    public int bombs = 3;            // bombes que queden

    float nextFireTime = 0f;         // moment a partir del qual es pot tornar a disparar

    void Update()
    {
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

    // Rotació que mira des del morro cap al punt on apunta el ratolí.
    Quaternion GetAimRotation()
    {
        Vector3 direction = ship.GetAimPoint() - firePoint.position;
        return Quaternion.LookRotation(direction);
    }

    void FireLaser()
    {
        // No el fem fill de la nau: un cop disparat, ha d'anar recte pel seu compte.
        Instantiate(laserPrefab, firePoint.position, GetAimRotation());
    }

    void FireBomb()
    {
        GameObject bombObject = Instantiate(bombPrefab, firePoint.position, GetAimRotation());

        // La bomba explota en arribar al punt apuntat, per això li diem a quina distància és.
        Bomb bomb = bombObject.GetComponent<Bomb>();
        bomb.maxDistance = Vector3.Distance(firePoint.position, ship.GetAimPoint());

        bombs--;
        Debug.Log("Bombes restants: " + bombs);   // provisional, fins que fem el HUD
    }
}
