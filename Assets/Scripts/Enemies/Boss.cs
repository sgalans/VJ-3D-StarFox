using System.Collections;
using UnityEngine;

// Boss final. Fases: persecució, dos orbes, l'orbe que vola, els ulls i el medalló.
// Els punts febles tenen un Target cadascun. Els trets surten del medalló.
public class Boss : MonoBehaviour
{
    [Header("Persecució")]
    public float chaseDistance = 120f;   // a aquesta distància comença a fugir
    public float chaseSpeed = 15f;       // més lent que el raïl perquè l'atrapem
    public float fightDistance = 35f;    // on s'atura la nau

    [Header("Punts febles")]
    public Target[] orbs;                // surten d'un en un
    public Target floatingOrb;           // el que vola
    public Target[] eyes;                // surten tots dos alhora
    public float pauseTime = 2f;         // descans entre fases
    public float appearTime = 0.8f;

    [Header("Ràfegues")]
    public GameObject projectilePrefab;
    public BossMedallion medallion;
    public float shotInterval = 0.25f;
    public float attackWait = 1.2f;
    public float chargeTime = 0.5f;      // el medalló s'encén per avisar
    public int firstShots = 4;           // trets per ràfega al principi
    public int secondShots = 6;          // a partir del segon orbe
    public int fanShots = 3;             // trets en ventall a l'última fase
    public float fanAngle = 10f;

    [Header("Cop de mazo")]
    public Transform leftMace;
    public Transform rightMace;
    public float moveTime = 0.6f;
    public float swingTime = 0.9f;
    public float swingAngle = 45f;
    public float secondMaceDelay = 0.9f;

    [Header("Mort")]
    public GameObject smallExplosion;
    public GameObject bigExplosion;
    public int smallExplosions = 8;
    public float explosionInterval = 0.2f;
    public float shrinkTime = 0.3f;

    Transform player;
    RailMover railMover;
    Vector3 startPosition;
    bool fighting = false;
    int phase = 0;               // 0 primer orbe, 1 segon orbe, 2 ulls, 3 medalló
    bool resting = false;
    bool rightMaceTurn = true;

    void Start()
    {
        startPosition = transform.position;

        HideAll(orbs);
        HideAll(eyes);
        floatingOrb.gameObject.SetActive(false);

        SetDeathSound(orbs);
        SetDeathSound(eyes);
        floatingOrb.deathSound = Sfx.BossWeakPointDestroyed;
        medallion.GemTarget().deathSound = Sfx.BossWeakPointDestroyed;

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            railMover = player.GetComponentInParent<RailMover>();
        }
    }

    void Update()
    {
        if (player == null)
            return;

        // Encara no hi hem arribat, l'esperem al lloc inicial.
        if (DistanceToPlayer() > chaseDistance)
        {
            transform.position = startPosition;
            return;
        }

        if (!fighting)
        {
            fighting = true;
            StartCoroutine(Fight());
        }

        // Si la nau ens atrapa parem el raïl, si no fugim.
        if (PlayerIsClose())
            railMover.moving = false;
        else if (railMover.moving)
            transform.position -= transform.forward * chaseSpeed * Time.deltaTime;
    }

    void SetDeathSound(Target[] targets)
    {
        for (int i = 0; i < targets.Length; i++)
            targets[i].deathSound = Sfx.BossWeakPointDestroyed;
    }

    void HideAll(Target[] targets)
    {
        for (int i = 0; i < targets.Length; i++)
            targets[i].gameObject.SetActive(false);
    }

    // Des del raïl, perquè moure's cap als costats no compti.
    float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, railMover.transform.position);
    }

    bool PlayerIsClose()
    {
        return DistanceToPlayer() <= fightDistance;
    }

    bool CanAttack()
    {
        return !resting && player.gameObject.activeInHierarchy && DistanceToPlayer() <= chaseDistance;
    }

    // Els ulls destruïts valen null.
    int CountEyes()
    {
        int count = 0;
        for (int i = 0; i < eyes.Length; i++)
        {
            if (eyes[i] != null)
                count++;
        }
        return count;
    }

    // ---------- Fases ----------

    // L'ordre del combat. Els atacs van a part, a Attacks().
    IEnumerator Fight()
    {
        AudioManager.PlayMusic(Music.Boss);
        StartCoroutine(Attacks());

        while (!PlayerIsClose())
            yield return null;

        // Primer orbe.
        yield return StartCoroutine(Appear(orbs[0].transform));
        while (orbs[0] != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);
        resting = false;

        // Segon orbe.
        phase = 1;
        yield return StartCoroutine(Appear(orbs[1].transform));
        while (orbs[1] != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);
        resting = false;

        // Orbe que vola.
        yield return StartCoroutine(Appear(floatingOrb.transform));
        while (floatingOrb != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);

        // Els dos ulls alhora.
        StartCoroutine(Appear(eyes[0].transform));
        yield return StartCoroutine(Appear(eyes[1].transform));
        resting = false;

        phase = 2;
        while (CountEyes() > 0)
            yield return null;

        // Última fase: el medalló.
        resting = true;
        medallion.EndCharge();
        yield return new WaitForSeconds(pauseTime);
        medallion.MakeWeakPoint();
        AudioManager.Play(Sfx.BossWeakPointAppear);
        resting = false;

        phase = 3;
        while (medallion.GemTarget() != null)
            yield return null;

        // Parem els atacs perquè no faci mal un cop mort.
        StopAllCoroutines();
        medallion.EndCharge();
        StartCoroutine(Die());
    }

    // Fa créixer un orbe o un ull perquè no aparegui de cop.
    IEnumerator Appear(Transform part)
    {
        part.localScale = Vector3.zero;
        part.gameObject.SetActive(true);
        AudioManager.Play(Sfx.BossWeakPointAppear);

        float time = 0f;
        while (time < appearTime)
        {
            time += Time.deltaTime;
            if (part == null)
                yield break;

            part.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, time / appearTime);
            yield return null;
        }
    }

    // ---------- Atacs ----------

    IEnumerator Attacks()
    {
        while (true)
        {
            if (phase == 0)
            {
                yield return StartCoroutine(ChargedBurst(firstShots));
            }
            else if (phase == 1)
            {
                yield return StartCoroutine(ChargedBurst(secondShots));
            }
            else
            {
                yield return StartCoroutine(ChargedBurst(secondShots));
                yield return new WaitForSeconds(attackWait);
                yield return StartCoroutine(MaceAttack());
            }
        }
    }

    // Un mazo, o els dos si només queda un ull o cap.
    IEnumerator MaceAttack()
    {
        Transform firstMace = leftMace;
        Transform secondMace = rightMace;
        if (rightMaceTurn)
        {
            firstMace = rightMace;
            secondMace = leftMace;
        }
        rightMaceTurn = !rightMaceTurn;

        if (CountEyes() == 1 || phase == 3)
        {
            StartCoroutine(Swing(firstMace));
            yield return new WaitForSeconds(secondMaceDelay);
            yield return StartCoroutine(Swing(secondMace));
        }
        else
        {
            yield return StartCoroutine(Swing(firstMace));
        }
    }

    // Abans de la ràfega el medalló s'encén per avisar.
    IEnumerator ChargedBurst(int shots)
    {
        yield return new WaitForSeconds(Mathf.Max(0f, attackWait - chargeTime));

        if (!CanAttack())
        {
            yield return new WaitForSeconds(chargeTime);
            yield break;
        }

        medallion.StartCharge(chargeTime);
        yield return new WaitForSeconds(chargeTime);
        yield return StartCoroutine(Burst(shots));
        medallion.EndCharge();
    }

    IEnumerator Burst(int shots)
    {
        for (int i = 0; i < shots; i++)
        {
            if (CanAttack())
            {
                Transform firePoint = medallion.firePoint;
                Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);

                // A l'última fase dispara en ventall.
                int count = 1;
                if (phase == 3)
                    count = fanShots;
                for (int j = 0; j < count; j++)
                {
                    float angle = (j - (count - 1) / 2f) * fanAngle;
                    Instantiate(projectilePrefab, firePoint.position, aim * Quaternion.Euler(0f, angle, 0f));
                }

                medallion.Shot();
                AudioManager.Play(Sfx.EnemyShot);
            }
            yield return new WaitForSeconds(shotInterval);
        }
    }

    // Cop de mazo: s'aixeca, es posa al costat, fa un arc i torna.
    IEnumerator Swing(Transform mace)
    {
        // Durant la persecució els mazos no hi arriben.
        if (!CanAttack() || !PlayerIsClose())
            yield break;

        Vector3 rest = mace.localPosition;
        Quaternion restRotation = mace.localRotation;

        float side = 1f;
        if (rest.x < 0f)
            side = -1f;

        // S'aixeca per avisar.
        Vector3 raised = rest + new Vector3(side * 4f, 8f, 0f);
        AudioManager.Play(Sfx.BossMaceRaise);
        yield return StartCoroutine(MoveMace(mace, raised, restRotation));

        // Es posa a l'alçada de la nau, girat cap al costat.
        Vector3 ship = transform.InverseTransformPoint(player.position);
        Quaternion turn = Quaternion.Euler(0f, side * swingAngle, 0f);
        Vector3 start = turn * new Vector3(0f, ship.y, ship.z);

        Vector3 hitDirection = turn * new Vector3(-side, 0f, 0f);
        Vector3 headDirection = turn * Vector3.forward;
        yield return StartCoroutine(MoveMace(mace, start, Quaternion.LookRotation(hitDirection, headDirection)));

        // Pica.
        AudioManager.Play(Sfx.BossMaceSwing);
        float speed = 2f * swingAngle / swingTime;
        float time = 0f;
        while (time < swingTime)
        {
            time += Time.deltaTime;
            mace.RotateAround(transform.position, Vector3.up, -side * speed * Time.deltaTime);
            yield return null;
        }

        // Torna.
        yield return StartCoroutine(MoveMace(mace, rest, restRotation));
    }

    // Mou el mazo amb SmoothStep perquè arrenqui i freni suau.
    IEnumerator MoveMace(Transform mace, Vector3 target, Quaternion targetRotation)
    {
        Vector3 from = mace.localPosition;
        Quaternion fromRotation = mace.localRotation;
        float time = 0f;
        while (time < moveTime)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / moveTime);
            mace.localPosition = Vector3.Lerp(from, target, t);
            mace.localRotation = Quaternion.Slerp(fromRotation, targetRotation, t);
            yield return null;
        }
    }

    // ---------- Mort ----------

    // Explosions petites i una de gran al final.
    IEnumerator Die()
    {
        // Avisem ara perquè la nau ja no pugui perdre vides.
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
            gameManager.Victory();
        AudioManager.Play(Sfx.BossExplosion);

        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        for (int i = 0; i < smallExplosions; i++)
        {
            // Z per davant perquè el cos no tapi l'explosió.
            Vector3 point = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 10f), 5f);
            Instantiate(smallExplosion, transform.TransformPoint(point), Quaternion.identity);
            yield return new WaitForSeconds(explosionInterval);
        }

        Instantiate(bigExplosion, transform.position, Quaternion.identity);

        float time = 0f;
        while (time < shrinkTime)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.one * Mathf.SmoothStep(1f, 0f, time / shrinkTime);
            yield return null;
        }

        Destroy(gameObject);
    }
}
