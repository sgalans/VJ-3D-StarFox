using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

// Funcions per crear els menús per codi: grups, textos i botons.
// Els botons són còpies del Play again del game over, perquè tots tinguin el mateix estil.
public static class MenuUI
{
    public static readonly Color Gold = new Color(1f, 0.85f, 0.3f);

    // Objecte buit a tota la pantalla, per amagar diversos elements alhora.
    public static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject group = new GameObject(name, typeof(RectTransform));
        group.transform.SetParent(parent, false);
        Stretch(group.GetComponent<RectTransform>());
        return group;
    }

    // Vel fosc perquè el text es llegeixi bé.
    public static void CreateVeil(Transform parent, float alpha)
    {
        GameObject veil = CreateGroup("Veil", parent);
        Image image = veil.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, alpha);
        image.raycastTarget = false;
    }

    // Copia el botó, li canvia el text i fa que cridi action.
    public static GameObject CreateButton(Button template, Transform parent, string label,
                                          Vector2 position, UnityAction action)
    {
        Button button = Object.Instantiate(template, parent);
        button.name = label + "Button";

        // Així també es treu la crida a RestartGame de l'Inspector.
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);
        AddSounds(button);

        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;

        TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null)
            text.text = label;

        return button.gameObject;
    }

    // So en passar-hi per sobre i en clicar.
    public static void AddSounds(Button button)
    {
        if (button == null)
            return;

        button.onClick.AddListener(PlayClick);

        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();   // per si el botó ja en tenia
        AddTrigger(trigger, EventTriggerType.PointerEnter);
        AddTrigger(trigger, EventTriggerType.Move);
    }

    static void AddTrigger(EventTrigger trigger, EventTriggerType type)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(PlayHover);
        trigger.triggers.Add(entry);
    }

    static void PlayClick()
    {
        AudioManager.Play(Sfx.UiClick);
    }

    // L'EventTrigger sempre passa les dades de l'esdeveniment, encara que no les fem servir.
    static void PlayHover(BaseEventData data)
    {
        AudioManager.Play(Sfx.UiHover);
    }

    public static TextMeshProUGUI CreateText(string name, Transform parent, string content, float size,
                                             Color color, Vector2 position, Vector2 boxSize)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = boxSize;

        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;   // que no tapi els clics
        return text;
    }

    // Botó seleccionat perquè el menú funcioni amb les fletxes i Enter.
    public static void Select(GameObject button)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button);
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
