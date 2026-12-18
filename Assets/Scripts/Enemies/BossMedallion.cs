using UnityEngine;

// Medalló del boss. D'aquí surten els trets, i la gemma brilla abans de cada ràfega
// A l'última fase es torna daurada i s'hi pot disparar
public class BossMedallion : MonoBehaviour
{
    public Transform firePoint;          // d'on surten els trets
    public Renderer gem;

    [Header("Llum de la gemma")]
    public Color glowColor = new Color(1f, 0.15f, 0f);
    public float idleGlow = 0.4f;
    public float chargedGlow = 3f;
    public float shotGlow = 4f;
    public float shotFadeTime = 0.15f;
    public float releaseTime = 0.3f;

    [Header("Punt feble")]
    public Material weakPointMaterial;   // el mateix dels orbes i els ulls
    public Color weakPointGlow = new Color(1f, 0.65f, 0.1f);
    public float weakPointIdleGlow = 1.4f;

    [Header("Balanceig")]
    public float swayAngle = 5f;
    public float swaySpeed = 1.5f;

    Vector3 gemScale;
    MaterialPropertyBlock block;
    float charge = 0f;           // 0 apagada, 1 carregada
    float chargeTarget = 0f;
    float chargeSpeed = 1f;
    float flash = 0f;

    void Start()
    {
        gemScale = gem.transform.localScale;
        // MaterialPropertyBlock canvia només aquesta gemma, no el material compaortit
        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * swaySpeed) * swayAngle);

        if (gem == null)
            return;

        charge = Mathf.MoveTowards(charge, chargeTarget, chargeSpeed * Time.deltaTime);
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime / shotFadeTime);

        float glow = Mathf.Lerp(idleGlow, chargedGlow, charge) + shotGlow * flash;
        gem.GetPropertyBlock(block);
        block.SetColor("_EmissionColor", glowColor * glow);
        gem.SetPropertyBlock(block);

        // També s'infla una mica perquè es vegi de lluny
        gem.transform.localScale = gemScale * (1f + 0.35f * charge + 0.2f * flash);
    }

    // El boss la crida abans d'una ràfega
    public void StartCharge(float time)
    {
        chargeTarget = 1f;
        chargeSpeed = 1f / Mathf.Max(time, 0.01f);
    }

    public void EndCharge()
    {
        chargeTarget = 0f;
        chargeSpeed = 1f / releaseTime;
    }

    public void Shot()
    {
        flash = 1f;
    }

    public void MakeWeakPoint()
    {
        gem.sharedMaterial = weakPointMaterial;
        glowColor = weakPointGlow;
        idleGlow = weakPointIdleGlow;
        flash = 1f;
        gem.GetComponent<Collider>().enabled = true;
    }

    // Torna null quan la destrueixen
    public Target GemTarget()
    {
        if (gem == null)
            return null;
        return gem.GetComponent<Target>();
    }
}
