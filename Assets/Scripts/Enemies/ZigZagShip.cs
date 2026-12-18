using UnityEngine;

// Enemic que fa ziga-zaga: es posa davant del jugador i el segueix movent-se
// de costat a costat mentre dispara. Al cap d'una estona marxa.
public class ZigZagShip : MonoBehaviour
{
    enum State { Waiting, Weaving, Leaving }

    public float activationDistance = 100f;

    [Header("Ziga-zaga")]
    public float holdDistance = 45f;    // davant del jugador
    public float height = 2f;
    public float amplitude = 8f;
    public float frequency = 1.2f;
    public float moveSpeed = 30f;
    public float maxBank = 35f;
    public float weaveTime = 8f;        // segons que acompanya el jugador

    [Header("Sortida")]
    public float leaveSpeed = 50f;
    public float leaveTime = 3f;
    public float maxHeight = 14f;       // perquè no travessi el sostre del castell

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;

    State state = State.Waiting;
    Transform player;
    Transform rail;
    RailMover railMover;
    float weaveStartTime;
    float nextFireTime;
    Vector3 leaveDirection;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            rail = player.parent;
            railMover = rail.GetComponent<RailMover>();
        }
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
            case State.Weaving:
                UpdateWeaving();
                break;
            case State.Leaving:
                UpdateLeaving();
                break;
        }
    }

    void UpdateWaiting()
    {
        if (!player.gameObject.activeInHierarchy)
            return;

        if (Vector3.Distance(transform.position, player.position) < activationDistance)
            StartWeaving();
    }

    void StartWeaving()
    {
        state = State.Weaving;
        weaveStartTime = Time.time;
        nextFireTime = Time.time + fireRate;

        // Ens fem fills del raïl, com la nau del jugador, i ens movem en local.
        transform.SetParent(rail, true);
    }

    void UpdateWeaving()
    {
        float t = Time.time - weaveStartTime;

        float x = Mathf.Sin(t * frequency) * amplitude;
        // Agafem el punt del raïl de més endavant perquè segueixi les corbes.
        float ahead = railMover.GetDistance() + holdDistance;
        Quaternion aheadRotation = railMover.path.GetRotation(ahead);
        Vector3 point = railMover.path.GetPosition(ahead) + aheadRotation * new Vector3(x, height, 0f);
        Vector3 target = rail.InverseTransformPoint(point);

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, moveSpeed * Time.deltaTime);

        // Mira cap al jugador i s'inclina cap on es mou.
        float bank = Mathf.Cos(t * frequency) * maxBank;
        transform.rotation = aheadRotation * Quaternion.Euler(0f, 180f, bank);

        if (!player.gameObject.activeInHierarchy || t > weaveTime)
        {
            StartLeaving();
            return;
        }

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void StartLeaving()
    {
        state = State.Leaving;

        // Ens deslliguem del raïl perquè no salti amb ell si el jugador reapareix.
        transform.SetParent(null, true);

        Vector3 forward = railMover.path.GetRotation(railMover.GetDistance() + holdDistance) * Vector3.forward;
        leaveDirection = (forward + Vector3.up * 0.5f).normalized;
        Destroy(gameObject, leaveTime);
    }

    void UpdateLeaving()
    {
        Vector3 position = transform.position + leaveDirection * leaveSpeed * Time.deltaTime;
        position.y = Mathf.Min(position.y, maxHeight);
        transform.position = position;

        Quaternion targetRotation = Quaternion.LookRotation(leaveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 3f * Time.deltaTime);
    }

    void Shoot()
    {
        Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);
        Instantiate(projectilePrefab, firePoint.position, aim);
        AudioManager.Play(Sfx.EnemyShot);
    }
}
