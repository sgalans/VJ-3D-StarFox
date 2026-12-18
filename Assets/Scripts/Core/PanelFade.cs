using UnityEngine;

// Fa que un panell aparegui a poc a poc cada vegada que s'activa.
// El CanvasGroup canvia la transparència de tot el panell alhora.
[RequireComponent(typeof(CanvasGroup))]
public class PanelFade : MonoBehaviour
{
    public float fadeTime = 0.5f;
    public Transform title;           // text que a més creix
    public float startScale = 0.7f;

    CanvasGroup group;
    float time;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        time = 0f;
        Show(0f);
    }

    void Update()
    {
        if (time >= fadeTime)
            return;

        // Temps sense escalar perquè també funcioni en pausa.
        time += Time.unscaledDeltaTime;
        Show(Mathf.SmoothStep(0f, 1f, time / fadeTime));
    }

    void Show(float t)
    {
        group.alpha = t;
        if (title != null)
            title.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, t);
    }
}
