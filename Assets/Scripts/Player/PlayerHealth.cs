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

    int shield;
    float invulnerableUntil = 0f;            // moment fins al qual la nau no rep mal

    void Start()
    {
        shield = maxShield;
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
    }

    // La crida el barrel roll perquè la nau no rebi mal mentre gira. Amb Max no escurcem
    // mai una invulnerabilitat més llarga, com la de quan la nau reapareix.
    public void MakeInvulnerable(float seconds)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
    }

    // La crida el Supply Ring en recollir-lo. L'escut no pot passar del màxim.
    public void AddShield(int amount)
    {
        shield = Mathf.Min(shield + amount, maxShield);
        Debug.Log("Escut: " + shield);   // provisional, fins que fem el HUD
    }

    // El GameManager la crida quan la nau reapareix després de perdre una vida.
    // Uns segons d'invulnerabilitat perquè no es mori just en tornar.
    public void ResetShield()
    {
        shield = maxShield;
        invulnerableUntil = Time.time + respawnInvulnerable;
    }

    // Per al HUD i per als objectes recollibles.
    public int GetShield()
    {
        return shield;
    }
}
