using System.Collections;
using UnityEngine;

// Boss final: un mag encaputxat que espera a la recta final i controla dos mazos.
// El combat és sempre igual i el porta Fight():
//   1. Persecució: fuig disparant, més a poc a poc que la nau, fins que l'atrapem.
//   2. Surt un orbe i cal destruir-lo.
//   3. Surt el segon orbe, i les ràfegues són més llargues.
//   4. Surt un tercer orbe que vola per davant del boss, i cal seguir-lo amb la mira.
//   5. S'encenen els ulls i també ataca amb un mazo.
//   6. Quan perd un ull, ataca amb els dos mazos seguits.
//   7. Sense ulls, el medalló es torna daurat i és l'últim punt feble. Dispara en
//      ventall i sempre ataca amb els dos mazos.
// La vida la porten els orbes (també el que vola), els ulls i la gemma del medalló, cadascun amb el seu
// component Target.
// El mal dels mazos el fa el seu component DamageOnContact.
// Els trets surten del medalló que porta al coll (BossMedallion), que s'encén abans
// de cada ràfega perquè el jugador sàpiga d'on vindran i quan.
public class Boss : MonoBehaviour
{
    [Header("Persecució")]
    public float chaseDistance = 120f;   // metres de la nau a partir dels quals comença a fugir
    public float chaseSpeed = 15f;       // més lent que el raïl (25), perquè la nau l'atrapi
    public float fightDistance = 35f;    // metres davant del boss on s'atura la nau

    [Header("Punts febles")]
    public Target[] orbs;                // surten d'un en un
    public Target floatingOrb;           // el que vola (FloatingOrb), surt després dels altres
    public Target[] eyes;                // surten tots dos alhora
    public float pauseTime = 2f;         // segons de descans entre fases
    public float appearTime = 0.8f;      // segons que triga a créixer un orbe o un ull

    [Header("Ràfegues")]
    public GameObject projectilePrefab;
    public BossMedallion medallion;      // d'on surten els trets
    public float shotInterval = 0.25f;   // segons entre els trets d'una ràfega
    public float attackWait = 1.2f;      // segons entre atac i atac
    public float chargeTime = 0.5f;      // part de l'espera en què el medalló s'encén per avisar
    public int firstShots = 4;           // trets per ràfega fins al primer orbe
    public int secondShots = 6;          // trets per ràfega a partir del segon
    public int fanShots = 3;             // trets que surten alhora a l'última fase, en ventall
    public float fanAngle = 10f;         // graus entre dos trets del ventall

    [Header("Cop de mazo")]
    public Transform leftMace;
    public Transform rightMace;
    public float moveTime = 0.6f;        // segons per aixecar el mazo, per preparar-lo i per tornar
    public float swingTime = 0.9f;       // segons que dura el cop
    public float swingAngle = 45f;       // graus cap al costat on comença i acaba el cop
    public float secondMaceDelay = 0.9f; // segons entre el cop d'un mazo i el de l'altre

    [Header("Mort")]
    public GameObject smallExplosion;    // surten unes quantes seguides per tot el cos
    public GameObject bigExplosion;      // l'última, que el fa desaparèixer
    public int smallExplosions = 8;
    public float explosionInterval = 0.2f;   // segons entre una i la següent
    public float shrinkTime = 0.3f;          // segons que triga a encongir-se al final

    Transform player;
    RailMover railMover;
    Vector3 startPosition;
    bool fighting = false;
    int phase = 0;               // 0: primer orbe, 1: segon orbe i el que vola, 2: ulls, 3: medalló
    bool resting = false;        // true durant el descans entre fases, quan no ataca
    bool rightMaceTurn = true;   // a quin mazo li toca picar

    void Start()
    {
        startPosition = transform.position;

        // Els punts febles comencen amagats, perquè encara no s'hi pugui disparar.
        HideAll(orbs);
        HideAll(eyes);
        floatingOrb.gameObject.SetActive(false);

        // En destruir un orbe o un ull sona un so més fort que el d'un enemic normal.
        SetDeathSound(orbs);
        SetDeathSound(eyes);
        floatingOrb.deathSound = Sfx.BossWeakPointDestroyed;
        medallion.GemTarget().deathSound = Sfx.BossWeakPointDestroyed;

        // Com els altres enemics, busquem el jugador per l'etiqueta. El raïl és el seu pare.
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

        // Encara no ha arribat, o ha mort i ha tornat enrere: l'esperem al lloc inicial.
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

        // Quan la nau ens atrapa, parem el raïl. Si no, fugim cap enrere, sempre de cara
        // a la nau. Si el raïl està parat perquè el jugador ha mort, no ens movem.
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

    // Mesurem des del raïl i no des de la nau, perquè moure's cap als costats no compti.
    float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, railMover.transform.position);
    }

    bool PlayerIsClose()
    {
        return DistanceToPlayer() <= fightDistance;
    }

    // No ataquem mentre descansem, ni si el jugador ha mort (la nau està desactivada).
    bool CanAttack()
    {
        return !resting && player.gameObject.activeInHierarchy && DistanceToPlayer() <= chaseDistance;
    }

    // Quan un Target es queda sense vida es destrueix, i llavors a la llista val null.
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

    // Porta l'ordre del combat. Els atacs van a part, a Attacks(), i segons la fase
    // en què som disparen més o menys.
    IEnumerator Fight()
    {
        AudioManager.PlayMusic(Music.Boss);
        StartCoroutine(Attacks());

        // Persecució: dispara mentre fuig, i esperem que la nau l'atrapi.
        while (!PlayerIsClose())
            yield return null;   // esperem al fotograma següent i ho tornem a mirar

        // Primer orbe: esperem fins que el jugador el destrueixi.
        yield return StartCoroutine(Appear(orbs[0].transform));
        while (orbs[0] != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);
        resting = false;

        // Segon orbe, amb ràfegues més llargues.
        phase = 1;
        yield return StartCoroutine(Appear(orbs[1].transform));
        while (orbs[1] != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);
        resting = false;

        // Orbe que vola. Els atacs són els mateixos que amb el segon orbe: la dificultat
        // és seguir-lo.
        yield return StartCoroutine(Appear(floatingOrb.transform));
        while (floatingOrb != null)
            yield return null;

        resting = true;
        yield return new WaitForSeconds(pauseTime);

        // S'encenen els dos ulls alhora, per això el primer no l'esperem.
        StartCoroutine(Appear(eyes[0].transform));
        yield return StartCoroutine(Appear(eyes[1].transform));
        resting = false;

        phase = 2;
        while (CountEyes() > 0)
            yield return null;

        // Última fase: el medalló es torna daurat i ja s'hi pot disparar.
        resting = true;
        medallion.EndCharge();
        yield return new WaitForSeconds(pauseTime);
        medallion.MakeWeakPoint();
        AudioManager.Play(Sfx.BossWeakPointAppear);
        resting = false;

        phase = 3;
        while (medallion.GemTarget() != null)
            yield return null;

        // Aturem els atacs a mitges, perquè el boss no faci mal un cop derrotat.
        StopAllCoroutines();
        medallion.EndCharge();
        StartCoroutine(Die());
    }

    // Fa créixer un orbe o un ull des de zero, perquè no aparegui de cop.
    IEnumerator Appear(Transform part)
    {
        part.localScale = Vector3.zero;
        part.gameObject.SetActive(true);
        AudioManager.Play(Sfx.BossWeakPointAppear);

        float time = 0f;
        while (time < appearTime)
        {
            time += Time.deltaTime;
            // El jugador el pot destruir mentre encara creix.
            if (part == null)
                yield break;

            part.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, time / appearTime);
            yield return null;
        }
    }

    // ---------- Atacs ----------

    // Es va repetint durant tot el combat, i el que fa depèn de la fase.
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
                // A les dues últimes fases, després de la ràfega pica amb els mazos.
                yield return StartCoroutine(ChargedBurst(secondShots));
                yield return new WaitForSeconds(attackWait);
                yield return StartCoroutine(MaceAttack());
            }
        }
    }

    // Pica amb un mazo o, si al boss només li queda un ull o ja no en té, amb els dos seguits.
    IEnumerator MaceAttack()
    {
        Transform firstMace = leftMace;
        Transform secondMace = rightMace;
        if (rightMaceTurn)
        {
            firstMace = rightMace;
            secondMace = leftMace;
        }
        rightMaceTurn = !rightMaceTurn;   // el pròxim cop comença l'altre

        if (CountEyes() == 1 || phase == 3)
        {
            // No esperem que el primer acabi, el segon surt quan encara s'està movent.
            StartCoroutine(Swing(firstMace));
            yield return new WaitForSeconds(secondMaceDelay);
            yield return StartCoroutine(Swing(secondMace));
        }
        else
        {
            yield return StartCoroutine(Swing(firstMace));
        }
    }

    // Espera entre atacs i ràfega. Al final de l'espera el medalló es carrega, i és
    // l'avís que ara dispararà. Si ara no pot atacar (descansa o la nau ha mort),
    // el medalló no s'encén, perquè no avisi d'un atac que no arribarà.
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
            // Cada tret va cap on és la nau en aquell moment, així movent-se s'esquiva.
            if (CanAttack())
            {
                Transform firePoint = medallion.firePoint;
                Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);

                // A l'última fase surten uns quants trets alhora, oberts cap als costats
                // i amb el del mig apuntant a la nau.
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

    // Cop de mazo: s'aixeca, es posa al costat de la nau, fa un arc al voltant del boss
    // i torna al seu lloc.
    IEnumerator Swing(Transform mace)
    {
        // Durant la persecució els mazos no hi arriben.
        if (!CanAttack() || !PlayerIsClose())
            yield break;   // surt de la corrutina sense fer el cop

        Vector3 rest = mace.localPosition;
        Quaternion restRotation = mace.localRotation;

        float side = 1f;       // mazo de la dreta
        if (rest.x < 0f)
            side = -1f;        // mazo de l'esquerra

        // 1. S'aixeca. És l'avís perquè el jugador es prepari.
        Vector3 raised = rest + new Vector3(side * 4f, 8f, 0f);
        AudioManager.Play(Sfx.BossMaceRaise);
        yield return StartCoroutine(MoveMace(mace, raised, restRotation));

        // 2. Es posa a l'alçada on és la nau ara, però girat cap al costat. A partir d'aquí
        // ja no canvia d'alçada, i el jugador té temps d'apartar-se.
        Vector3 ship = transform.InverseTransformPoint(player.position);
        Quaternion turn = Quaternion.Euler(0f, side * swingAngle, 0f);
        Vector3 start = turn * new Vector3(0f, ship.y, ship.z);

        // El mazo queda estirat: la cara que pica (Z) mira cap on es mourà, i el cap (Y)
        // mira enfora, amb el mànec cap al boss.
        Vector3 hitDirection = turn * new Vector3(-side, 0f, 0f);
        Vector3 headDirection = turn * Vector3.forward;
        yield return StartCoroutine(MoveMace(mace, start, Quaternion.LookRotation(hitDirection, headDirection)));

        // 3. Pica: gira al voltant del boss fins a l'altre costat.
        AudioManager.Play(Sfx.BossMaceSwing);
        float speed = 2f * swingAngle / swingTime;   // graus per segon
        float time = 0f;
        while (time < swingTime)
        {
            time += Time.deltaTime;
            mace.RotateAround(transform.position, Vector3.up, -side * speed * Time.deltaTime);
            yield return null;
        }

        // 4. Torna al seu lloc.
        yield return StartCoroutine(MoveMace(mace, rest, restRotation));
    }

    // Porta el mazo des d'on és fins a la posició i la rotació indicades, arrencant
    // i frenant a poc a poc.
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

    // Unes quantes explosions petites per tot el cos i una de gran al final, que tapa
    // com s'encongeix.
    IEnumerator Die()
    {
        // Avisem el GameManager de seguida, perquè la nau ja no pugui perdre vides
        // mentre el boss desapareix. Ell s'espera a mostrar el panell de victòria.
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
            gameManager.Victory();
        AudioManager.Play(Sfx.BossExplosion);

        // Sense col·lisionadors, els mazos no poden fer mal mentre desapareix.
        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        for (int i = 0; i < smallExplosions; i++)
        {
            // Un punt a l'atzar del cos, en metres des del centre del boss. La Z és sempre
            // per davant, perquè el cos no tapi l'explosió.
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
