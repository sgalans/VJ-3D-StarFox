using UnityEngine;

// Qualsevol cosa que es pot destruir a trets (de moment, un cub de prova, i més
// endavant els enemics). Té uns punts de vida i, quan arriben a 0, desapareix.
public class Target : MonoBehaviour
{
    public int health = 3;

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
            Die();
    }

    void Die()
    {
        // Més endavant aquí hi posarem l'explosió i el so.
        Destroy(gameObject);
    }
}
