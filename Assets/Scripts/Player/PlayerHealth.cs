using UnityEngine;

// Escut i vides de la nau. L'escut baixa en rebre mal. Si arriba a 0 es perd una
// vida i l'escut es torna a omplir. Sense vides, és game over.
// Necessita un Collider marcat com a trigger i un Rigidbody kinematic al mateix
// objecte perquè Unity cridi OnTriggerEnter quan la nau toca alguna cosa.
public class PlayerHealth : MonoBehaviour
{
    public int maxShield = 100;
    public int lives = 3;
    public float invulnerableTime = 1f;   // segons sense rebre mal després d'un cop

    int shield;
    float invulnerableUntil = 0f;         // moment fins al qual la nau no rep mal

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

        shield -= amount;
        invulnerableUntil = Time.time + invulnerableTime;
        Debug.Log("Escut: " + shield + "  Vides: " + lives);   // provisional, fins que fem el HUD

        if (shield <= 0)
            LoseLife();
    }

    void LoseLife()
    {
        lives--;

        if (lives > 0)
        {
            // Més endavant: explosió, fos a negre i tornar a l'últim checkpoint.
            shield = maxShield;
            Debug.Log("Vida perduda. Vides: " + lives);
        }
        else
        {
            // Més endavant: pantalla de game over.
            shield = 0;
            Debug.Log("GAME OVER");
        }
    }

    // Per al HUD i per als objectes recollibles.
    public int GetShield()
    {
        return shield;
    }

    public int GetLives()
    {
        return lives;
    }
}
