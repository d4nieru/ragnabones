using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject preferencesMenu;
    [SerializeField] private GameObject creditsMenu;

    [Header("Game")]
    [SerializeField] private int gameSceneIndex = 1;

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitter le jeu");
    }

    // --- Préférences ---
    public void OpenPreferences()
    {
        mainMenu.SetActive(false);
        preferencesMenu.SetActive(true);
        creditsMenu.SetActive(false);
    }

    // --- Crédits ---
    public void OpenCredits()
    {
        mainMenu.SetActive(false);
        preferencesMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }

    // --- Retour au Menu Principal ---
    public void ReturnToMainMenu()
    {
        mainMenu.SetActive(true);
        preferencesMenu.SetActive(false);
        creditsMenu.SetActive(false);
    }
}
