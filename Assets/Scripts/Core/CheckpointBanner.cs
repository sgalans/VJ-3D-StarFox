using System.Collections;
using TMPro;
using UnityEngine;

// Cartell "CHECKPOINT" que surt un moment a la pantalla quan la nau passa per un checkpoint,
// perquè el jugador sàpiga que si ara perd una vida ja no tornarà tan enrere.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos.
public class CheckpointBanner : MonoBehaviour
{
    public float popTime = 0.25f;    // segons que triga a aparèixer
    public float showTime = 1.5f;    // segons que es queda quiet a la pantalla
    public float hideTime = 0.5f;    // segons que triga a desaparèixer
    public float popScale = 1.6f;    // comença més gran i s'encongeix, perquè es noti

    TextMeshProUGUI text;

    // Crea el cartell com a fill de "parent", just per sota de la imatge del fos
    // perquè el fos a negre també el tapi.
    public static CheckpointBanner Create(Transform parent, int siblingIndex)
    {
        GameObject banner = new GameObject("CheckpointBanner", typeof(RectTransform));
        banner.transform.SetParent(parent, false);
        banner.transform.SetSiblingIndex(siblingIndex);

        // Al centre de la pantalla, una mica amunt perquè no tapi la retícula.
        RectTransform rect = banner.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 180f);
        rect.sizeDelta = new Vector2(800f, 120f);

        CheckpointBanner result = banner.AddComponent<CheckpointBanner>();
        result.text = banner.AddComponent<TextMeshProUGUI>();
        result.text.text = "CHECKPOINT";
        result.text.fontSize = 64;
        result.text.fontStyle = FontStyles.Bold;
        result.text.alignment = TextAlignmentOptions.Center;
        result.text.color = new Color(1f, 0.85f, 0.3f, 0f);   // daurat, com els punts febles, i invisible
        result.text.raycastTarget = false;                     // que no tapi els clics als botons
        return result;
    }

    public void Show()
    {
        // Si ja s'estava mostrant, tornem a començar.
        StopAllCoroutines();
        StartCoroutine(ShowSequence());
    }

    IEnumerator ShowSequence()
    {
        // Apareix: de transparent i gran a opac i a la mida normal.
        float time = 0f;
        while (time < popTime)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / popTime);
            SetAlpha(t);
            transform.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, t);
            yield return null;
        }
        SetAlpha(1f);
        transform.localScale = Vector3.one;

        yield return new WaitForSeconds(showTime);

        // Desapareix a poc a poc.
        time = 0f;
        while (time < hideTime)
        {
            time += Time.deltaTime;
            SetAlpha(1f - time / hideTime);
            yield return null;
        }
        SetAlpha(0f);
    }

    void SetAlpha(float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}
