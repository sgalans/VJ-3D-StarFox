using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Controla la nau del jugador: moviment amb WASD dins d'un rectangle, apuntar amb
// el ratolí i inclinació. La nau és filla del RailAnchor, per això treballem amb
// la posició LOCAL (X, Y): el raïl ja s'encarrega d'avançar i de girar.
public class PlayerShip : MonoBehaviour
{
    [Header("Moviment")]
    public float moveSpeed = 15f;   // metres per segon
    public float limitX = 10f;      // la nau no pot sortir de [-limitX, limitX]
    public float limitY = 6f;       // ni de [-limitY, limitY]

    [Header("Rotació")]
    public float maxRoll = 40f;          // graus d'inclinació lateral en moure's de costat
    public float rotationSmooth = 8f;    // com més gran, més ràpid gira cap a la rotació desitjada

    [Header("Apuntar")]
    public Camera cam;
    public RectTransform reticle;        // la imatge de la retícula (UI)
    public float aimDistance = 60f;      // metres davant de la càmera on apuntem si no hi ha res
    public float maxAimDistance = 200f;  // fins on mirem si hi ha alguna cosa sota la retícula

    [Header("Retícula")]
    public float idleAlpha = 0.75f;      // opacitat quan no apuntem a res que es pugui destruir
    public float targetAlpha = 0.4f;     // opacitat quan sí que hi apuntem
    public float targetScale = 0.8f;     // mida quan hi apuntem (1 = la normal)
    public float reticleSpeed = 10f;     // com de ràpid canvia, 10 vol dir una dècima de segon

    Image reticleImage;
    float reticleFocus = 0f;             // 0 = en repòs, 1 = sobre un objectiu
    BarrelRoll barrelRoll;
    float roll = 0f;        // inclinació lateral actual
    Vector3 aimPoint;       // punt del món on apunta el ratolí (el farem servir per disparar)

    void Start()
    {
        barrelRoll = GetComponent<BarrelRoll>();
        reticleImage = reticle.GetComponent<Image>();

        // La retícula substitueix el cursor del sistema.
        Cursor.visible = false;
    }

    void Update()
    {
        // En pausa (timeScale 0) no fem cas del teclat ni del ratolí.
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

        // Direcció segons les tecles: -1, 0 o 1 en cada eix.
        float horizontal = 0f;
        float vertical = 0f;
        if (keyboard.aKey.isPressed) horizontal -= 1f;
        if (keyboard.dKey.isPressed) horizontal += 1f;
        if (keyboard.sKey.isPressed) vertical -= 1f;
        if (keyboard.wKey.isPressed) vertical += 1f;

        // Durant el barrel roll anem més ràpid de costat, i així també serveix per esquivar.
        float sideSpeed = moveSpeed;
        if (barrelRoll.IsRolling())
            sideSpeed *= barrelRoll.sideBoost;

        Vector3 position = transform.localPosition;
        position.x += horizontal * sideSpeed * Time.deltaTime;
        position.y += vertical * moveSpeed * Time.deltaTime;

        // No deixem sortir la nau del rectangle permès.
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, -limitY, limitY);
        position.z = 0f;
        transform.localPosition = position;

        // Inclinació lateral: cap a la dreta és un gir negatiu al voltant de Z.
        // Hi anem a poc a poc perquè no faci salts en prémer o deixar anar la tecla.
        float targetRoll = -horizontal * maxRoll;
        roll = Mathf.Lerp(roll, targetRoll, rotationSmooth * Time.deltaTime);
    }

    void Aim()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        // La retícula es dibuixa just on és el cursor (en píxels de pantalla).
        Vector2 mousePosition = mouse.position.ReadValue();
        reticle.position = mousePosition;

        // Llancem un raig des de la càmera que passa pel cursor.
        Ray ray = cam.ScreenPointToRay(mousePosition);

        // Si el raig toca alguna cosa sòlida, apuntem just a aquell punt. Com que el
        // làser surt de la nau i no de la càmera, si apuntéssim sempre a aimDistance
        // només encertaríem els objectes que són just a aquella distància.
        // Ignorem els triggers perquè el raig no topi amb la hitbox de la nostra nau.
        bool onTarget = false;
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxAimDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            aimPoint = hit.point;
            // Com el làser: si té vida, es pot destruir.
            onTarget = hit.collider.GetComponentInParent<Target>() != null;
        }
        else
        {
            aimPoint = ray.origin + ray.direction * aimDistance;
        }

        UpdateReticle(onTarget);
    }

    // Sobre una cosa que es pot destruir, la retícula s'encongeix i es torna més
    // transparent, perquè no tapi l'objectiu.
    // Hi anem a poc a poc perquè no faci pampallugues si l'objectiu entra i surt.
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
        // Rotació que fa que el morro miri cap al punt apuntat. Fem servir el "amunt"
        // del raïl perquè la nau no quedi cap per avall a les corbes.
        Vector3 direction = aimPoint - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction, transform.parent.up);

        // Hi afegim la inclinació lateral (gir al voltant de l'eix Z de la nau).
        Quaternion targetRotation = lookRotation * Quaternion.Euler(0f, 0f, roll);

        // Slerp: cada fotograma ens acostem una part del que falta, i així el gir és
        // suau i frena en arribar.
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmooth * Time.deltaTime);
    }

    // Els altres scripts (els làsers) faran servir aquest punt per saber cap on disparar.
    public Vector3 GetAimPoint()
    {
        return aimPoint;
    }
}
