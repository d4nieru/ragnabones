using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTest : MonoBehaviour
{
    [SerializeField] private AudioSettingsSO settings;
    [SerializeField] private InputActionReference testAudioAction;

    private void OnEnable()
    {
        testAudioAction.action.performed += OnTest;
        testAudioAction.action.Enable();
    }

    private void OnDisable()
    {
        testAudioAction.action.performed -= OnTest;
        testAudioAction.action.Disable();
    }

    private void OnTest(InputAction.CallbackContext ctx)
    {
        Debug.Log("INPUT ACTION TRIGGERED");

        settings.Music = Random.Range(0f, 1f);
        settings.NotifyChanged();
    }
}
