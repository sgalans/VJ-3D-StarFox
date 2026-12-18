using UnityEngine;

// Torreta (mag dret). No es mou, però es gira cap al jugador i li dispara.
// Gira a poc a poc perquè es pugui esquivar.
public class Turret : MonoBehaviour
{
    enum State { Idle, Tracking }

    public Transform head;                  // apunta al jugador
    public Transform body;                  // només gira cap als costats
    public float range = 90f;
    public float turnSpeed = 60f;

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;
    public float aimTolerance = 10f;        // graus d'error per poder disparar

    State state = State.Idle;
    Transform player;
    float nextFireTime;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        if (player == null)
            return;

        switch (state)
        {
            case State.Idle:
                if (PlayerInRange())
                {
                    state = State.Tracking;
                    // Una mica d'esperas abans del primer tret.
                    nextFireTime = Time.time + fireRate * 0.5f;
                }
                break;

            case State.Tracking:
                if (!PlayerInRange())
                {
                    state = State.Idle;
                    break;
                }
                TrackPlayer();
                break;
        }
    }

    bool PlayerInRange()
    {
        if (!player.gameObject.activeInHierarchy)
            return false;

        if (Vector3.Distance(transform.position, player.position) > range)
            return false;

        // Només dispara si és davant del jugador, no per l'esquena.
        Vector3 toTurret = transform.position - player.position;
        return Vector3.Dot(toTurret, player.parent.forward) > 0f;
    }

    void TrackPlayer()
    {
        Quaternion targetRotation = Quaternion.LookRotation(player.position - head.position);

        // RotateTowards limita la velocitat de gir.
        head.rotation = Quaternion.RotateTowards(head.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // El cos només gira en horitzontal, perquè el mag no es tombi.
        body.rotation = Quaternion.Euler(0f, head.eulerAngles.y, 0f);

        bool aimed = Quaternion.Angle(head.rotation, targetRotation) < aimTolerance;
        if (aimed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Surt cap on apunta head, així si encara no l'ha atrapat pot fallar.
        Instantiate(projectilePrefab, firePoint.position, head.rotation);
        AudioManager.Play(Sfx.EnemyShot);
    }
}
