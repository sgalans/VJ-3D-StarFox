using UnityEngine;

// Es posa a qualsevol objecte que faci mal a la nau en tocar-lo (obstacles,
// edificis...). Només guarda quant de mal fa, i PlayerHealth el llegeix.
// L'objecte ha de tenir un col·lisionador (Box collider).
public class DamageOnContact : MonoBehaviour
{
    public int damage = 20;
}
