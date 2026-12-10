using UnityEngine;
using UnityEngine.InputSystem;

// Dispara làsers amb el clic esquerre. Mantenint el botó premut, en dispara un
// cada fireRate segons. Els làsers surten del morro de la nau cap al punt apuntat.
public class PlayerShooting : MonoBehaviour
{
    public GameObject laserPrefab;
    public Transform firePoint;      // punt buit al morro de la nau, d'on surten els trets
    public PlayerShip ship;          // per saber cap on apunta
    public float fireRate = 0.15f;   // segons entre tret i tret

    float nextFireTime = 0f;         // moment a partir del qual es pot tornar a disparar

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        if (mouse.leftButton.isPressed && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Fire()
    {
        // El làser mira des del morro cap al punt on apunta el ratolí.
        Vector3 direction = ship.GetAimPoint() - firePoint.position;
        Quaternion rotation = Quaternion.LookRotation(direction);

        // No el fem fill de la nau: un cop disparat, ha d'anar recte pel seu compte.
        Instantiate(laserPrefab, firePoint.position, rotation);
    }
}
