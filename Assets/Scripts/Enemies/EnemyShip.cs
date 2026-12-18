using UnityEngine;

// Enemic que ve de cara: espera fins que el jugador s'acosta, s'encara cap a ell,
// avança recte i dispara.
public class EnemyShip : MonoBehaviour
{
    enum State { Waiting, Attacking }

    public float activationDistance = 120f;
    public float speed = 20f;
    public float attackTime = 6f;            // segons atacant abans de desaparèixer

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.2f;
    public float minShootDistance = 15f;     // massa a prop ja no dispara

    State state = State.Waiting;
    Transform player;
    float nextFireTime;

    void Start()
    {
        // Un prefab no pot tenir referències de l'escena, per això fem servir l'etiqueta.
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

        // S'encara una sola vegada i després va recte, així es pot esquivar.
        transform.rotation = Quaternion.LookRotation(player.position - transform.position);

        nextFireTime = Time.time + fireRate * 0.5f;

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
        if (!player.gameObject.activeInHierarchy)
            return false;

        Vector3 toPlayer = player.position - transform.position;

        // Només disparem si el jugador és davant i prou lluny.
        bool inFront = Vector3.Dot(toPlayer, transform.forward) > 0f;
        return inFront && toPlayer.magnitude > minShootDistance;
    }

    void Shoot()
    {
        Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);
        Instantiate(projectilePrefab, firePoint.position, aim);
        AudioManager.Play(Sfx.EnemyShot);
    }
}
