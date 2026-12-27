using UnityEngine;

public class AudioDebugKey : MonoBehaviour
{
    public AudioSettingsSO settings;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            settings.Music = Random.Range(0f, 1f);
            settings.NotifyChanged();
        }
    }
}
