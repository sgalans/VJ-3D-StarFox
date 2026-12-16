using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

// Funcions per crear per codi els elements que comparteixen el menú principal i el de pausa:
// grups, textos i botons. Els botons són còpies del botó "Play again" del game over,
// perquè tots els menús tinguin el mateix estil.
public static class MenuUI
{
    public static readonly Color Gold = new Color(1f, 0.85f, 0.3f);   // daurat, com el cartell de checkpoint

    // Objecte buit que ocupa tota la pantalla, per poder amagar diversos elements alhora.
    public static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject group = new GameObject(name, typeof(RectTransform));
        group.transform.SetParent(parent, false);
        Stretch(group.GetComponent<RectTransform>());
        return group;
    }

    // Vel fosc a tota la pantalla, perquè el text es llegeixi bé per sobre del nivell.
    public static void CreateVeil(Transform parent, float alpha)
    {
        GameObject veil = CreateGroup("Veil", parent);
        Image image = veil.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, alpha);
        image.raycastTarget = false;
    }

    // Copia el botó de mostra, li canvia el text i fa que cridi "action" en lloc del que cridava.
    public static GameObject CreateButton(Button template, Transform parent, string label,
                                          Vector2 position, UnityAction action)
    {
        Button button = Object.Instantiate(template, parent);
        button.name = label + "Button";

        // Un esdeveniment nou treu també la crida a RestartGame posada a l'Inspector.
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

    // Sons d'un botó: un en passar-hi el ratolí o en moure's amb les fletxes, i un altre en clicar-lo.
    // Fa servir un EventTrigger, que rep els mateixos esdeveniments que el botó.
    public static void AddSounds(Button button)
    {
        if (button == null)
            return;

        button.onClick.AddListener(() => AudioManager.Play(Sfx.UiClick));

        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();   // per si el botó és còpia d'un que ja en tenia
        AddTrigger(trigger, EventTriggerType.PointerEnter, Sfx.UiHover);
        AddTrigger(trigger, EventTriggerType.Move, Sfx.UiHover);
    }

    static void AddTrigger(EventTrigger trigger, EventTriggerType type, Sfx sound)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(data => AudioManager.Play(sound));
        trigger.triggers.Add(entry);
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
        text.raycastTarget = false;   // que no tapi els clics als botons
        return text;
    }

    // Deixa un botó seleccionat perquè el menú també es pugui fer servir amb les fletxes i Enter.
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
