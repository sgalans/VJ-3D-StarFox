using UnityEngine;

// Torreta fixa, amb l'aspecte d'un mag dret: no es mou del lloc, però quan el
// jugador és a l'abast es gira cap a ell i li dispara. Gira a una velocitat
// limitada perquè el jugador la pugui esquivar movent-se ràpid.
// La vida la porta el component Target i el mal per xoc el DamageOnContact.
public class Turret : MonoBehaviour
{
    enum State { Idle, Tracking }

    public Transform head;                  // punt buit que apunta al jugador en totes direccions
    public Transform body;                  // el mag, que només gira cap als costats
    public float range = 90f;               // a quina distància comença a seguir el jugador
    public float turnSpeed = 60f;           // graus per segon

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;           // segons entre tret i tret
    public float aimTolerance = 10f;        // graus d'error permesos per disparar

    State state = State.Idle;
    Transform player;
    float nextFireTime;

    void Start()
    {
        // Com a la nau enemiga, busquem el jugador per l'etiqueta.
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
                    // Una mica d'espera abans del primer tret perquè el jugador la vegi.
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
        // Si el jugador ha mort i està amagat, no el seguim.
        if (!player.gameObject.activeInHierarchy)
            return false;

        if (Vector3.Distance(transform.position, player.position) > range)
            return false;

        // Només ataquem si la torreta és al davant del jugador, mirant la direcció
        // del raïl (el pare de la nau). Un cop passada, no dispara per l'esquena.
        Vector3 toTurret = transform.position - player.position;
        return Vector3.Dot(toTurret, player.parent.forward) > 0f;
    }

    void TrackPlayer()
    {
        // Rotació que faria mirar el cap cap al jugador.
        Quaternion targetRotation = Quaternion.LookRotation(player.position - head.position);

        // RotateTowards avança com a molt turnSpeed graus per segon, així el gir té
        // una velocitat màxima i no s'enganxa al jugador a l'instant.
        head.rotation = Quaternion.RotateTowards(head.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // El cos només copia el gir horitzontal. Si també copiés la inclinació,
        // el mag es tombaria enrere quan el jugador vola per sobre seu.
        body.rotation = Quaternion.Euler(0f, head.eulerAngles.y, 0f);

        // Només disparem quan ja apuntem prou bé cap al jugador.
        bool aimed = Quaternion.Angle(head.rotation, targetRotation) < aimTolerance;
        if (aimed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // El tret surt de la punta de la vareta en la direcció on apunta head, no
        // directe al jugador, així si encara no l'ha atrapat del tot pot fallar.
        Instantiate(projectilePrefab, firePoint.position, head.rotation);
        AudioManager.Play(Sfx.EnemyShot);
    }
}
