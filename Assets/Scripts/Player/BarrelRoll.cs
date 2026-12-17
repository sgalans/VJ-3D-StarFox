using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Barrel roll: amb Espai el cotxe fa una volta sencera sobre si mateix.
// Mentre gira no rep mal, els trets enemics hi reboten (EnemyProjectile) i es mou
// més ràpid de costat (PlayerShip).
public class BarrelRoll : MonoBehaviour
{
    public Transform model;          // el que gira: només el cotxe, no tota la nau
    public float rollTime = 0.5f;    // segons que dura la volta
    public float cooldown = 3f;      // segons d'espera entre una volta i la següent
    public float sideBoost = 1.5f;   // per quant es multiplica la velocitat lateral
    public TrailRenderer[] trails;   // esteles als costats del cotxe, només mentre gira

    PlayerHealth playerHealth;
    bool rolling = false;
    float nextRollTime = 0f;         // moment a partir del qual es pot tornar a girar

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Si la nau es desactiva a mitja volta, Unity atura la corrutina. Ho deixem tot
    // a lloc perquè en reaparèixer no surti girada.
    void OnDisable()
    {
        rolling = false;
        SetTrails(false);
        model.localRotation = Quaternion.identity;
    }

    void Update()
    {
        // En pausa (timeScale 0) no fem cas del teclat ni del ratolí.
        if (Time.timeScale == 0f)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.spaceKey.wasPressedThisFrame && !rolling && Time.time >= nextRollTime)
        {
            // Girem cap on es mou la nau. Si no es mou de costat, cap a la dreta.
            // Cap a la dreta és un gir negatiu al voltant de Z.
            float direction = -1f;
            if (keyboard.aKey.isPressed && !keyboard.dKey.isPressed)
                direction = 1f;

            StartCoroutine(Roll(direction));
        }
    }

    IEnumerator Roll(float direction)
    {
        rolling = true;
        SetTrails(true);
        playerHealth.MakeInvulnerable(rollTime);
        AudioManager.Play(Sfx.BarrelRoll);

        float time = 0f;
        while (time < rollTime)
        {
            time += Time.deltaTime;

            // "left" és la part de la volta que falta, de 1 a 0. En elevar-la al quadrat,
            // el gir comença de pressa i frena al final.
            float left = 1f - Mathf.Clamp01(time / rollTime);
            float angle = 360f * (1f - left * left);
            model.localRotation = Quaternion.Euler(0f, 0f, direction * angle);

            yield return null;   // esperem al fotograma següent
        }

        model.localRotation = Quaternion.identity;
        rolling = false;
        SetTrails(false);
        nextRollTime = Time.time + cooldown;
    }

    // En apagar-les no desapareixen de cop: el tros ja dibuixat s'esvaeix sol.
    void SetTrails(bool active)
    {
        for (int i = 0; i < trails.Length; i++)
            trails[i].emitting = active;
    }

    public bool IsRolling()
    {
        return rolling;
    }

    // Per al HUD: part de l'espera que ja ha passat, de 0 (acabem de girar) a 1 (a punt).
    public float GetCharge()
    {
        if (rolling)
            return 0f;

        return Mathf.Clamp01(1f - (nextRollTime - Time.time) / cooldown);
    }
}
