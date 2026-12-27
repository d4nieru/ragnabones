using UnityEngine;

public class SettingsPanels : MonoBehaviour
{
    [Header("All Panels")]
    [SerializeField] private GameObject[] panels;

    private GameObject currentPanel;

    private void Awake()
    {
        // on prend le premier panel actif comme panel courant
        foreach (var panel in panels)
        {
            if (panel.activeSelf)
            {
                currentPanel = panel;
                break;
            }
        }
    }

    public void OpenPanel(GameObject panelToOpen)
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        panelToOpen.SetActive(true);
        currentPanel = panelToOpen;
    }

    public void returnToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
