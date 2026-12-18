using UnityEngine;
using UnityEngine.UI;

// Menú de pausa: el títol PAUSED i els botons Resume, Settings i Main menu, per sobre de la
// partida aturada. L'obre i el tanca el GameManager amb la tecla Esc.
// No és a l'escena: el crea el GameManager en començar la partida, dins del mateix
// Canvas que la imatge del fos, igual que el menú principal.
public class PauseMenu : MonoBehaviour
{
    GameObject buttons;                  // el títol i els botons, per amagar-los tots alhora
    GameObject resumeButton;
    GameObject settingsButton;
    SettingsPanel settingsPanel;

    public static PauseMenu Create(Transform parent, int siblingIndex, GameManager gameManager,
                                   Button buttonTemplate)
    {
        GameObject root = MenuUI.CreateGroup("PauseMenu", parent);
        root.transform.SetSiblingIndex(siblingIndex);

        PauseMenu menu = root.AddComponent<PauseMenu>();
        MenuUI.CreateVeil(root.transform, 0.5f);

        menu.buttons = MenuUI.CreateGroup("Buttons", root.transform);
        Transform group = menu.buttons.transform;
        MenuUI.CreateText("Title", group, "PAUSED", 72f, MenuUI.Gold,
                          new Vector2(0f, 110f), new Vector2(800f, 100f)).fontStyle = TMPro.FontStyles.Bold;
        menu.resumeButton = MenuUI.CreateButton(buttonTemplate, group, "Resume",
                                                new Vector2(0f, 0f), gameManager.Resume);
        menu.settingsButton = MenuUI.CreateButton(buttonTemplate, group, "Settings",
                                                  new Vector2(0f, -80f), menu.ShowSettings);
        MenuUI.CreateButton(buttonTemplate, group, "Main menu",
                            new Vector2(0f, -160f), gameManager.ReturnToMenu);

        // El panell de Settings va dins del menú de pausa, i així queda sobre el mateix vel fosc.
        menu.settingsPanel = SettingsPanel.Create(root.transform, buttonTemplate, menu.HideSettings);

        root.SetActive(false);
        return menu;
    }

    public void Show()
    {
        gameObject.SetActive(true);
        settingsPanel.Hide();
        buttons.SetActive(true);
        MenuUI.Select(resumeButton);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void ShowSettings()
    {
        buttons.SetActive(false);
        settingsPanel.Show();
    }

    // El botó Back de Settings i la tecla Esc tornen als botons de la pausa.
    public void HideSettings()
    {
        settingsPanel.Hide();
        buttons.SetActive(true);
        MenuUI.Select(settingsButton);
    }

    public bool IsSettingsOpen()
    {
        return settingsPanel.IsOpen();
    }
}
