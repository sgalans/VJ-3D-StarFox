using UnityEngine;

// Nau enemiga que ve de cara: espera quieta fins que el jugador s'apropa,
// llavors s'encara cap a ell, avança en línia recta i li dispara.
// La vida la porta el component Target i el mal per xoc el DamageOnContact.
public class EnemyShip : MonoBehaviour
{
    enum State { Waiting, Attacking }

    public float activationDistance = 120f;  // a quina distància del jugador es posa en marxa
    public float speed = 20f;
    public float attackTime = 6f;            // segons atacant abans de desaparèixer

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.2f;            // segons entre tret i tret
    public float minShootDistance = 15f;     // massa a prop ja no dispara, seria injust

    State state = State.Waiting;
    Transform player;
    float nextFireTime;

    void Start()
    {
        // Un prefab no pot tenir referències a objectes de l'escena,
        // per això busquem la nau del jugador per la seva etiqueta.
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
            case State.Waiting:
                UpdateWaiting();
                break;
            case State.Attacking:
                UpdateAttacking();
                break;
        }
    }

    void UpdateWaiting()
    {
        if (Vector3.Distance(transform.position, player.position) < activationDistance)
            StartAttack();
    }

    void StartAttack()
    {
        state = State.Attacking;

        // Ens encarem cap al jugador una sola vegada i després anem rectes,
        // així el jugador pot esquivar la nau movent-se.
        transform.rotation = Quaternion.LookRotation(player.position - transform.position);

        // El primer tret arriba una mica més tard perquè el jugador la vegi venir.
        nextFireTime = Time.time + fireRate * 0.5f;

        // Quan ja ha passat de llarg no la necessitem més.
        Destroy(gameObject, attackTime);
    }

    void UpdateAttacking()
    {
        transform.position += transform.forward * speed * Time.deltaTime;

        if (Time.time >= nextFireTime && CanShoot())
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    bool CanShoot()
    {
        // Si el jugador ha mort i està amagat, no disparem.
        if (!player.gameObject.activeInHierarchy)
            return false;

        Vector3 toPlayer = player.position - transform.position;

        // Només disparem si el jugador és al davant (no un cop l'hem passat)
        // i encara és prou lluny.
        bool inFront = Vector3.Dot(toPlayer, transform.forward) > 0f;
        return inFront && toPlayer.magnitude > minShootDistance;
    }

    void Shoot()
    {
        // El tret surt apuntant on és el jugador en aquest moment.
        Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);
        Instantiate(projectilePrefab, firePoint.position, aim);
        AudioManager.Play(Sfx.EnemyShot);
    }
}
