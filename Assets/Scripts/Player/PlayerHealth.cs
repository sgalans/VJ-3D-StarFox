using UnityEngine;

// Escut de la nau. Si arriba a 0 avisa el GameManager.
// Cal un Collider trigger i un Rigidbody kinematic perquè funcioni OnTriggerEnter.
public class PlayerHealth : MonoBehaviour
{
    public GameManager gameManager;
    public int maxShield = 100;
    public float invulnerableTime = 1f;      // després d'un cop
    public float respawnInvulnerable = 2f;   // en reaparèixer
    public GameObject hitEffect;
    public float blinkTime = 0.1f;

    int shield;
    float invulnerableUntil = 0f;
    float blinkUntil = 0f;
    MeshRenderer[] carParts;

    void Start()
    {
        shield = maxShield;
        carParts = GetComponentsInChildren<MeshRenderer>();
    }

    void Update()
    {
        // Mentre és invulnerable el cotxe parpelleja.
        bool visible = true;
        if (Time.time < blinkUntil)
        {
            visible = Mathf.Repeat(Time.time, 2f * blinkTime) > blinkTime;
        }

        // Amaguem només el dibuix perquè es pugui continuar movent.
        for (int i = 0; i < carParts.Length; i++)
            carParts[i].enabled = visible;
    }

    void OnTriggerEnter(Collider other)
    {
        // Només fa mal el que té DamageOnContact.
        DamageOnContact danger = other.GetComponentInParent<DamageOnContact>();
        if (danger != null)
            TakeDamage(danger.damage);
    }

    public void TakeDamage(int amount)
    {
        // Un moment sense rebre mal, perquè un xoc no ens tregui tot l'escut.
        if (Time.time < invulnerableUntil)
            return;

        int before = shield;
        shield -= amount;
        invulnerableUntil = Time.time + invulnerableTime;
        blinkUntil = invulnerableUntil;

        if (shield <= 0)
        {
            shield = 0;
            gameManager.PlayerDestroyed();
            return;
        }

        AudioManager.Play(Sfx.PlayerHit);

        // Avís quan l'escut baixa del 25 %.
        float low = maxShield * 0.25f;
        if (before >= low && shield < low)
            AudioManager.Play(Sfx.ShieldLow);
        else
        {
            // Filles de la nau perquè avancin amb ella.
            Instantiate(hitEffect, transform.position, transform.rotation, transform);
        }
    }

    // La crida el barrel roll. Amb Max no escurcem una invulnerabilitat més llarga.
    public void MakeInvulnerable(float seconds)
    {
        invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
    }

    // La crida el Supply Ring.
    public void AddShield(int amount)
    {
        shield = Mathf.Min(shield + amount, maxShield);
    }

    // En reaparèixer, uns segons d'invulnerabilitat.
    public void ResetShield()
    {
        shield = maxShield;
        invulnerableUntil = Time.time + respawnInvulnerable;
        blinkUntil = invulnerableUntil;
    }

    public int GetShield()
    {
        return shield;
    }
}
