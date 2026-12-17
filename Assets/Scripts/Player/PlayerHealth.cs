using UnityEngine;

// Escut de la nau. Baixa en rebre mal i, si arriba a 0, avisa el GameManager,
// que és qui gestiona les vides i la mort.
// Necessita un Collider marcat com a trigger i un Rigidbody kinematic al mateix
// objecte perquè Unity cridi OnTriggerEnter quan la nau toca alguna cosa.
public class PlayerHealth : MonoBehaviour
{
    public GameManager gameManager;
    public int maxShield = 100;
    public float invulnerableTime = 1f;      // segons sense rebre mal després d'un cop
    public float respawnInvulnerable = 2f;   // segons sense rebre mal en reaparèixer
    public GameObject hitEffect;             // espurnes en perdre escut
    public float blinkTime = 0.1f;           // segons que el cotxe és visible o invisible quan parpelleja

    int shield;
    float invulnerableUntil = 0f;            // moment fins al qual la nau no rep mal
    float blinkUntil = 0f;                   // moment fins al qual el cotxe parpelleja
    MeshRenderer[] carParts;                 // les peces del model del cotxe

    void Start()
    {
        shield = maxShield;
        carParts = GetComponentsInChildren<MeshRenderer>();
    }

    void Update()
    {
        // Mentre la nau és invulnerable per un cop, el cotxe parpelleja. Així s'entén
        // per què pot travessar l'obstacle amb què ha xocat.
        bool visible = true;
        if (Time.time < blinkUntil)
        {
            // Repeat dona voltes de 0 a 2 * blinkTime: la primera meitat amagat, la segona visible.
            visible = Mathf.Repeat(Time.time, 2f * blinkTime) > blinkTime;
        }

        // Amaguem només el dibuix. Si desactivéssim la nau, no es podria moure ni disparar.
        for (int i = 0; i < carParts.Length; i++)
            carParts[i].enabled = visible;
    }

    // Unity la crida quan el trigger de la nau comença a tocar un altre col·lisionador.
    void OnTriggerEnter(Collider other)
    {
        // Només ens fa mal el que té DamageOnContact (obstacles, edificis...).
        DamageOnContact danger = other.GetComponentInParent<DamageOnContact>();
        if (danger != null)
            TakeDamage(danger.damage);
    }

    public void TakeDamage(int amount)
    {
        // Durant un moment després d'un cop no rebem mal, així un sol xoc no
        // ens treu l'escut sencer en pocs fotogrames.
        if (Time.time < invulnerableUntil)
            return;

        int before = shield;
        shield -= amount;
        invulnerableUntil = Time.time + invulnerableTime;
        blinkUntil = invulnerableUntil;

        if (shield <= 0)
        {
            // El so de l'explosió el posa el GameManager.
            shield = 0;
            gameManager.PlayerDestroyed();
            return;
        }

        AudioManager.Play(Sfx.PlayerHit);

        // Avís quan l'escut baixa del 25 %, que és quan el HUD comença a parpellejar.
        float low = maxShield * 0.25f;
        if (before >= low && shield < low)
            AudioManager.Play(Sfx.ShieldLow);
        else
        {
            // Les fem filles de la nau perquè avancin amb ella. Si no, quedarien enrere
            // i gairebé no es veurien.
            Instantiate(hitEffect, transform.position, transform.rotation, transform);
        }
    }

    // La crida el barrel roll perquè la nau no rebi mal mentre gira. Amb Max no escurcem
    // mai una invulnerabilitat més llarga, com la de quan la nau reapareix.
    // Aquí el cotxe no parpelleja, perquè el gir ja es veu prou.
    public void MakeInvulnerable(float seconds)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
    }

    // La crida el Supply Ring en recollir-lo. L'escut no pot passar del màxim.
    public void AddShield(int amount)
    {
        shield = Mathf.Min(shield + amount, maxShield);
    }

    // El GameManager la crida quan la nau reapareix després de perdre una vida.
    // Uns segons d'invulnerabilitat perquè no es mori just en tornar.
    public void ResetShield()
    {
        shield = maxShield;
        invulnerableUntil = Time.time + respawnInvulnerable;
        blinkUntil = invulnerableUntil;
    }

    // Per al HUD i per als objectes recollibles.
    public int GetShield()
    {
        return shield;
    }
}
