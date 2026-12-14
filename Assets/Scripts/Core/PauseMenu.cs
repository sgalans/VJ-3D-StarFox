using UnityEngine;
using UnityEngine.UI;

// Menú de pausa: el títol PAUSED i els botons Resume i Main menu, per sobre de la
// partida aturada. L'obre i el tanca el GameManager amb la tecla Esc.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el menú principal.
public class PauseMenu : MonoBehaviour
{
    GameObject resumeButton;

    public static PauseMenu Create(Transform parent, int siblingIndex, GameManager gameManager,
                                   Button buttonTemplate)
    {
        GameObject root = MenuUI.CreateGroup("PauseMenu", parent);
        root.transform.SetSiblingIndex(siblingIndex);

        PauseMenu menu = root.AddComponent<PauseMenu>();
        MenuUI.CreateVeil(root.transform, 0.5f);
        MenuUI.CreateText("Title", root.transform, "PAUSED", 72f, MenuUI.Gold,
                          new Vector2(0f, 110f), new Vector2(800f, 100f)).fontStyle = TMPro.FontStyles.Bold;
        menu.resumeButton = MenuUI.CreateButton(buttonTemplate, root.transform, "Resume",
                                                new Vector2(0f, 0f), gameManager.Resume);
        MenuUI.CreateButton(buttonTemplate, root.transform, "Main menu",
                            new Vector2(0f, -80f), gameManager.ReturnToMenu);

        root.SetActive(false);
        return menu;
    }

    public void Show()
    {
        gameObject.SetActive(true);
        MenuUI.Select(resumeButton);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
