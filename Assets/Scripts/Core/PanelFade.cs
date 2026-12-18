using UnityEngine;

// Fa que un panell de la UI aparegui a poc a poc cada vegada que s'activa.
// El CanvasGroup és un component d'Unity que canvia la transparència de tot el panell
// alhora: el fons, els textos i els botons.
[RequireComponent(typeof(CanvasGroup))]
public class PanelFade : MonoBehaviour
{
    public float fadeTime = 0.5f;     // segons que triga a aparèixer
    public Transform title;           // text que a més creix, buit si no n'hi ha cap
    public float startScale = 0.7f;   // mida amb què comença el títol

    CanvasGroup group;
    float time;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    // Unity la crida cada vegada que el panell s'activa amb SetActive(true).
    void OnEnable()
    {
        time = 0f;
        Show(0f);
    }

    void Update()
    {
        if (time >= fadeTime)
            return;

        // Temps sense escalar, perquè també funcioni al menú de pausa, amb el joc aturat.
        time += Time.unscaledDeltaTime;
        Show(Mathf.SmoothStep(0f, 1f, time / fadeTime));
    }

    // t va de 0 (invisible) a 1 (visible del tot).
    void Show(float t)
    {
        group.alpha = t;
        if (title != null)
            title.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, t);
    }
}
