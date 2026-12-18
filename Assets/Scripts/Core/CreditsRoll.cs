using TMPro;
using UnityEngine;

// Crèdits que pugen a poc a poc, com al final d'una pel·lícula.
// El RectMask2D retalla el text que surt de la finestra.
public class CreditsRoll : MonoBehaviour
{
    public float speed = 50f;            // píxels per segon

    RectTransform text;
    float windowHeight;

    public static CreditsRoll Create(Transform parent, Vector2 position, Vector2 size, string content)
    {
        GameObject window = new GameObject("CreditsWindow", typeof(RectTransform));
        window.transform.SetParent(parent, false);
        RectTransform rect = window.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        window.AddComponent<UnityEngine.UI.RectMask2D>();

        CreditsRoll roll = window.AddComponent<CreditsRoll>();
        roll.windowHeight = size.y;

        TextMeshProUGUI tmp = MenuUI.CreateText("Text", window.transform, content, 28f, Color.white,
                                                Vector2.zero, new Vector2(size.x, 100f));
        tmp.alignment = TextAlignmentOptions.Top;

        tmp.rectTransform.pivot = new Vector2(0.5f, 1f);
        tmp.rectTransform.sizeDelta = new Vector2(size.x, tmp.preferredHeight);
        roll.text = tmp.rectTransform;
        return roll;
    }

    void OnEnable()
    {
        if (text != null)
            text.anchoredPosition = new Vector2(0f, -windowHeight / 2f);
    }

    void Update()
    {
        Vector2 position = text.anchoredPosition;
        position.y += speed * Time.unscaledDeltaTime;

        // Quan ha sortit tot per dalt, torna a entrar per baix.
        if (position.y > windowHeight / 2f + text.sizeDelta.y)
            position.y = -windowHeight / 2f;

        text.anchoredPosition = position;
    }
}
