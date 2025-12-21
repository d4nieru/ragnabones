using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSettingsSO settings;
    [SerializeField] private AudioMixer mixer;

    private void Start()
    {
        ApplyVolumes();
    }
    private void OnEnable()
    {
        settings.onVolumeChanged.OnEventRaised += ApplyVolumes;
    }

    private void OnDisable()
    {
        settings.onVolumeChanged.OnEventRaised -= ApplyVolumes;
    }

    public void ApplyVolumes()
    {
        // MASTER GLOBAL (limite absolue)
        AudioListener.volume = settings.Master;

        // Volumes relatifs
        mixer.SetFloat("Music", ToDb(settings.Music));
        mixer.SetFloat("SFX", ToDb(settings.SFX));
         Debug.Log($"AudioManager initialized and volumes applied : Music to {settings.Music} | SFX to {settings.SFX}.");
    }

    private float ToDb(float value)
    {
        return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}
