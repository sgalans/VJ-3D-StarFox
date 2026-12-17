using UnityEngine;

// Nau enemiga que fa ziga-zaga: quan el jugador s'apropa, es col·loca davant seu
// i l'acompanya pel raïl movent-se de costat a costat mentre li dispara.
// Al cap d'una estona marxa endavant.
// La vida la porta el component Target i el mal per xoc el DamageOnContact.
public class ZigZagShip : MonoBehaviour
{
    enum State { Waiting, Weaving, Leaving }

    public float activationDistance = 100f;

    [Header("Ziga-zaga")]
    public float holdDistance = 45f;    // metres davant del jugador on es queda
    public float height = 2f;           // alçada respecte del raïl
    public float amplitude = 8f;        // metres que es desplaça a cada costat
    public float frequency = 1.2f;      // com més gran, més ràpid va de costat a costat
    public float moveSpeed = 30f;       // velocitat màxima per arribar a la seva posició
    public float maxBank = 35f;         // graus d'inclinació en canviar de direcció
    public float weaveTime = 8f;        // segons que acompanya el jugador

    [Header("Sortida")]
    public float leaveSpeed = 50f;
    public float leaveTime = 3f;        // segons abans de desaparèixer en marxar
    public float maxHeight = 14f;       // fins on puja en marxar, perquè no travessi el sostre del castell

    [Header("Trets")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;

    State state = State.Waiting;
    Transform player;
    Transform rail;           // l'objecte que recorre el raïl (pare de la nau del jugador)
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

        // Ens fem fills del raïl, com la nau del jugador. Així avancem amb ell
        // (també a les corbes) i només cal moure'ns en coordenades locals.
        // El true manté la posició al món en el moment de canviar de pare.
        transform.SetParent(rail, true);
    }

    void UpdateWeaving()
    {
        float t = Time.time - weaveStartTime;

        // Posició desitjada: davant del jugador i desplaçada de costat amb una ona.
        float x = Mathf.Sin(t * frequency) * amplitude;
        // Agafem el punt del raïl que hi ha més endavant, i no la línia recta, perquè
        // a les corbes segueixi el camí i no surti cap a un costat.
        float ahead = railMover.GetDistance() + holdDistance;
        Quaternion aheadRotation = railMover.path.GetRotation(ahead);
        Vector3 point = railMover.path.GetPosition(ahead) + aheadRotation * new Vector3(x, height, 0f);
        Vector3 target = rail.InverseTransformPoint(point);

        // MoveTowards fa que primer s'acosti a aquesta posició des d'on era i
        // després la segueixi, sense salts.
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, moveSpeed * Time.deltaTime);

        // Mira enrere, cap al jugador (180 graus), i s'inclina cap on es mou.
        // El cosinus és la velocitat de l'ona: màxim al centre i zero als extrems,
        // així la nau s'inclina més quan va més ràpid de costat.
        float bank = Mathf.Cos(t * frequency) * maxBank;
        transform.rotation = aheadRotation * Quaternion.Euler(0f, 180f, bank);

        // Si el jugador ha mort o ja fa prou estona que l'acompanyem, marxem.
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

        // Ens deslliguem del raïl perquè, si el jugador reapareix i el raïl salta
        // a una altra posició, aquesta nau no salti amb ell.
        transform.SetParent(null, true);

        // Marxem endavant, en la direcció del raïl al punt on som, i una mica amunt.
        Vector3 forward = railMover.path.GetRotation(railMover.GetDistance() + holdDistance) * Vector3.forward;
        leaveDirection = (forward + Vector3.up * 0.5f).normalized;
        Destroy(gameObject, leaveTime);
    }

    void UpdateLeaving()
    {
        Vector3 position = transform.position + leaveDirection * leaveSpeed * Time.deltaTime;
        position.y = Mathf.Min(position.y, maxHeight);
        transform.position = position;

        // Gira a poc a poc per mirar cap on marxa.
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
