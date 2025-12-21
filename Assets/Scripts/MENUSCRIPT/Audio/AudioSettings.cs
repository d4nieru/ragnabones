using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Audio Settings")]
public class AudioSettingsSO : ScriptableObject
{
    [Range(0f, 1f)] public float Master = 1f;
    [Range(0f, 1f)] public float Music = 1f;
    [Range(0f, 1f)] public float SFX = 1f;

      public VoidEventSO onVolumeChanged;

    public void NotifyChanged()
    {
        Debug.Log("NotifyChanged called");
        onVolumeChanged?.Raise();
    }
}
