using System.Collections;
using TMPro;
using UnityEngine;

// Cartell CHECKPOINT que surt un moment en passar per un checkpoint.
// El crea el GameManager en començar.
public class CheckpointBanner : MonoBehaviour
{
    public float popTime = 0.25f;
    public float showTime = 1.5f;
    public float hideTime = 0.5f;
    public float popScale = 1.6f;    // comença més gran i s'encongeix

    TextMeshProUGUI text;

    // Va just per sota de la imatge del fos.
    public static CheckpointBanner Create(Transform parent, int siblingIndex)
    {
        GameObject banner = new GameObject("CheckpointBanner", typeof(RectTransform));
        banner.transform.SetParent(parent, false);
        banner.transform.SetSiblingIndex(siblingIndex);

        // Una mica amunt perquè no tapi la retícula.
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
        result.text.color = new Color(1f, 0.85f, 0.3f, 0f);   // daurat i invisible
        result.text.raycastTarget = false;                     // que no tapi els clics
        return result;
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(ShowSequence());
    }

    IEnumerator ShowSequence()
    {
        // Apareix gran i transparent i s'encongeix.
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
