using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScript : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private InputActionReference[] moveActions;

    private bool isOpen = false;

    private void OnEnable()
    {
        pauseAction.action.Enable();
        pauseAction.action.performed += TogglePause;
    }

    private void OnDisable()
    {
        pauseAction.action.performed -= TogglePause;
        pauseAction.action.Disable();
    }

    private void TogglePause(InputAction.CallbackContext context)
    {
        isOpen = !isOpen;

        pauseMenuUI.SetActive(isOpen);
        Time.timeScale = isOpen ? 0f : 1f;

        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;

    
        foreach (var action in moveActions)
        {
            if (isOpen)
                action.action.Disable();
            else
                action.action.Enable();
        }
        
    }

    public void ResumeGame()
    {
        isOpen = false;
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        foreach (var action in moveActions)
        {
            action.action.Enable();
        }
    }

    
}
