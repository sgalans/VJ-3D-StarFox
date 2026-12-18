using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Nau del jugador: moviment amb WASD, apuntar amb el ratolí i inclinació.
// És filla del RailAnchor, per això es mou en X i Y locals.
public class PlayerShip : MonoBehaviour
{
    [Header("Moviment")]
    public float moveSpeed = 15f;
    public float limitX = 10f;
    public float limitY = 6f;

    [Header("Rotació")]
    public float maxRoll = 40f;          // graus d'inclinació en moure's de costat
    public float rotationSmooth = 8f;

    [Header("Apuntar")]
    public Camera cam;
    public RectTransform reticle;
    public float aimDistance = 60f;      // si no apuntem a res
    public float maxAimDistance = 200f;

    [Header("Retícula")]
    public float idleAlpha = 0.75f;
    public float targetAlpha = 0.4f;
    public float targetScale = 0.8f;
    public float reticleSpeed = 10f;

    Image reticleImage;
    float reticleFocus = 0f;             // 0 en repòs, 1 sobre un objectiu
    BarrelRoll barrelRoll;
    float roll = 0f;
    Vector3 aimPoint;       // punt on apunta el ratolí

    void Start()
    {
        barrelRoll = GetComponent<BarrelRoll>();
        reticleImage = reticle.GetComponent<Image>();

        Cursor.visible = false;
    }

    void Update()
    {
        // En pausa no fem cas del teclat ni del ratolí.
        if (Time.timeScale == 0f)
            return;

        Move();
        Aim();
        Rotate();
    }

    void Move()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;
        if (keyboard.aKey.isPressed) horizontal -= 1f;
        if (keyboard.dKey.isPressed) horizontal += 1f;
        if (keyboard.sKey.isPressed) vertical -= 1f;
        if (keyboard.wKey.isPressed) vertical += 1f;

        // Durant el barrel roll anem més ràpid de costat.
        float sideSpeed = moveSpeed;
        if (barrelRoll.IsRolling())
            sideSpeed *= barrelRoll.sideBoost;

        Vector3 position = transform.localPosition;
        position.x += horizontal * sideSpeed * Time.deltaTime;
        position.y += vertical * moveSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, -limitY, limitY);
        position.z = 0f;
        transform.localPosition = position;

        // Inclinació lateral, a poc a poc perquè no faci salts.
        float targetRoll = -horizontal * maxRoll;
        roll = Mathf.Lerp(roll, targetRoll, rotationSmooth * Time.deltaTime);
    }

    void Aim()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        Vector2 mousePosition = mouse.position.ReadValue();
        reticle.position = mousePosition;

        // Raig des de la càmera que passa pel cursor.
        Ray ray = cam.ScreenPointToRay(mousePosition);

        // Si toca alguna cosa apuntem a aquell punt, perquè el làser surt de la nau
        // i no de la càmera. Ignorem els triggers per no tocar la nostra nau.
        bool onTarget = false;
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxAimDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            aimPoint = hit.point;
            onTarget = hit.collider.GetComponentInParent<Target>() != null;
        }
        else
        {
            aimPoint = ray.origin + ray.direction * aimDistance;
        }

        UpdateReticle(onTarget);
    }

    // Sobre un objectiu la retícula s'encongeix i es fa transparent.
    void UpdateReticle(bool onTarget)
    {
        float goal = 0f;
        if (onTarget)
            goal = 1f;
        reticleFocus = Mathf.MoveTowards(reticleFocus, goal, reticleSpeed * Time.deltaTime);

        Color color = reticleImage.color;
        color.a = Mathf.Lerp(idleAlpha, targetAlpha, reticleFocus);
        reticleImage.color = color;
        reticle.localScale = Vector3.one * Mathf.Lerp(1f, targetScale, reticleFocus);
    }

    void Rotate()
    {
        // El morro mira al punt apuntat. Fem servir l'amunt del raïl per les corbes.
        Vector3 direction = aimPoint - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction, transform.parent.up);

        Quaternion targetRotation = lookRotation * Quaternion.Euler(0f, 0f, roll);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmooth * Time.deltaTime);
    }

    // Els làsers el fan servir per saber cap on disparar.
    public Vector3 GetAimPoint()
    {
        return aimPoint;
    }
}
