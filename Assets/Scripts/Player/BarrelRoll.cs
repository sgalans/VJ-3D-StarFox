using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Barrel roll amb Espai. Mentre gira no rep mal, els trets reboten i es mou
// més ràpid de costat.
public class BarrelRoll : MonoBehaviour
{
    public Transform model;          // només gira el cotxe
    public float rollTime = 0.5f;
    public float cooldown = 3f;
    public float sideBoost = 1.5f;
    public TrailRenderer[] trails;

    PlayerHealth playerHealth;
    bool rolling = false;
    float nextRollTime = 0f;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Si la nau es desactiva a mitja volta, ho deixem tot a lloc.
    void OnDisable()
    {
        rolling = false;
        SetTrails(false);
        model.localRotation = Quaternion.identity;
    }

    void Update()
    {
        // En pausa no fem cas del teclat ni del ratolí.
        if (Time.timeScale == 0f)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.spaceKey.wasPressedThisFrame && !rolling && Time.time >= nextRollTime)
        {
            // Girem cap on es mou la nau, o cap a la dreta si no es mou.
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

            // Amb el quadrat el gir comença ràpid i frena al final.
            float left = 1f - Mathf.Clamp01(time / rollTime);
            float angle = 360f * (1f - left * left);
            model.localRotation = Quaternion.Euler(0f, 0f, direction * angle);

            yield return null;
        }

        model.localRotation = Quaternion.identity;
        rolling = false;
        SetTrails(false);
        nextRollTime = Time.time + cooldown;
    }

    void SetTrails(bool active)
    {
        for (int i = 0; i < trails.Length; i++)
            trails[i].emitting = active;
    }

    public bool IsRolling()
    {
        return rolling;
    }

    // Per al HUD, de 0 a 1.
    public float GetCharge()
    {
        if (rolling)
            return 0f;

        return Mathf.Clamp01(1f - (nextRollTime - Time.time) / cooldown);
    }
}
