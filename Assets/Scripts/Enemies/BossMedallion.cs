using UnityEngine;

// Medalló que el boss porta penjat al coll. D'aquí surten els seus trets, així el
// jugador veu d'on venen. La gemma del mig avisa abans de cada ràfega: brilla cada
// vegada més mentre es carrega i fa un cop de llum amb cada tret.
// Durant la major part del combat no es pot destruir: el col·lisionador de la gemma
// està apagat, i és del mateix vermell que els trets i no daurat com els punts febles.
// A l'última fase el boss crida MakeWeakPoint() i la gemma es torna daurada i ja s'hi
// pot disparar. La vida la porta el component Target de la gemma.
// L'objecte que porta aquest script és el punt d'on penja, al coll, i el medalló es
// balanceja a poc a poc al seu voltant.
public class BossMedallion : MonoBehaviour
{
    public Transform firePoint;          // davant de la gemma, d'on surten els trets
    public Renderer gem;

    [Header("Llum de la gemma")]
    public Color glowColor = new Color(1f, 0.15f, 0f);
    public float idleGlow = 0.4f;        // intensitat quan no ataca
    public float chargedGlow = 3f;       // intensitat quan ha acabat de carregar
    public float shotGlow = 4f;          // intensitat que s'hi suma en cada tret
    public float shotFadeTime = 0.15f;   // segons que triga a apagar-se el cop de llum d'un tret
    public float releaseTime = 0.3f;     // segons que triga a tornar a la llum normal

    [Header("Punt feble")]
    public Material weakPointMaterial;   // el daurat dels orbes i els ulls
    public Color weakPointGlow = new Color(1f, 0.65f, 0.1f);
    public float weakPointIdleGlow = 1.4f;   // que brilli com els altres punts febles

    [Header("Balanceig")]
    public float swayAngle = 5f;         // graus cap a cada costat
    public float swaySpeed = 1.5f;       // radians per segon

    Vector3 gemScale;
    MaterialPropertyBlock block;
    float charge = 0f;           // de 0 (apagada) a 1 (carregada)
    float chargeTarget = 0f;
    float chargeSpeed = 1f;      // unitats de càrrega per segon
    float flash = 0f;            // de 1 (acaba de disparar) a 0

    void Start()
    {
        gemScale = gem.transform.localScale;
        // Amb un MaterialPropertyBlock canviem la llum només d'aquesta gemma, sense
        // tocar el material, que és compartit.
        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * swaySpeed) * swayAngle);

        // Quan el jugador destrueix la gemma, el medalló continua penjant però ja no brilla.
        if (gem == null)
            return;

        charge = Mathf.MoveTowards(charge, chargeTarget, chargeSpeed * Time.deltaTime);
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime / shotFadeTime);

        float glow = Mathf.Lerp(idleGlow, chargedGlow, charge) + shotGlow * flash;
        gem.GetPropertyBlock(block);
        block.SetColor("_EmissionColor", glowColor * glow);
        gem.SetPropertyBlock(block);

        // La gemma també s'infla una mica, perquè l'avís es vegi encara que sigui lluny.
        gem.transform.localScale = gemScale * (1f + 0.35f * charge + 0.2f * flash);
    }

    // El boss la crida abans d'una ràfega: la gemma s'encén del tot en aquests segons.
    public void StartCharge(float time)
    {
        chargeTarget = 1f;
        chargeSpeed = 1f / Mathf.Max(time, 0.01f);
    }

    // Quan acaba la ràfega (o el boss mor) la gemma torna a la llum normal.
    public void EndCharge()
    {
        chargeTarget = 0f;
        chargeSpeed = 1f / releaseTime;
    }

    public void Shot()
    {
        flash = 1f;
    }

    // La gemma passa a ser un punt feble: es torna daurada i s'hi pot disparar.
    public void MakeWeakPoint()
    {
        gem.sharedMaterial = weakPointMaterial;
        glowColor = weakPointGlow;
        idleGlow = weakPointIdleGlow;
        flash = 1f;   // un cop de llum, perquè es vegi el canvi
        gem.GetComponent<Collider>().enabled = true;
    }

    // La vida de la gemma. Quan la destrueixen torna null, com els orbes i els ulls.
    public Target GemTarget()
    {
        if (gem == null)
            return null;
        return gem.GetComponent<Target>();
    }
}
