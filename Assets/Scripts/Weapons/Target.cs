using UnityEngine;

// Qualsevol cosa que es pot destruir a trets (de moment, un cub de prova, i més
// endavant els enemics). Té uns punts de vida i, quan arriben a 0, desapareix.
public class Target : MonoBehaviour
{
    public int health = 3;
    public GameObject item;   // ítem que deixa en morir, buit si no en deixa cap

    public void TakeDamage(int amount)
    {
        // Una bomba pot tocar diverses parts del mateix objecte. Si ja ha mort no fem
        // res més, perquè no deixi dos ítems.
        if (health <= 0)
            return;

        health -= amount;
        if (health <= 0)
            Die();
    }

    void Die()
    {
        if (item != null)
            Instantiate(item, transform.position, Quaternion.identity);

        // Més endavant aquí hi posarem l'explosió i el so.
        Destroy(gameObject);
    }
}
