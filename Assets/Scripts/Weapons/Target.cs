using UnityEngine;

// Qualsevol cosa que es pot destruir a trets. Quan la vida arriba a 0, esclata.
public class Target : MonoBehaviour
{
    public int health = 3;
    public GameObject item;   // buit si no en deixa cap
    public GameObject deathEffect;

    // No surt a l'Inspector, el boss el canvia per als punts febles.
    [System.NonSerialized] public Sfx deathSound = Sfx.EnemyExplosion;

    public void TakeDamage(int amount)
    {
        // Una bomba pot tocar diverses parts del mateix objecte, així no deixa dos ítems.
        if (health <= 0)
            return;

        health -= amount;
        if (health <= 0)
            Die();
        else
            AudioManager.Play(Sfx.TargetHit);
    }

    void Die()
    {
        if (item != null)
            Instantiate(item, transform.position, Quaternion.identity);

        AudioManager.Play(deathSound);
        // Les partícules s'esborren soles quan acaben.
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
