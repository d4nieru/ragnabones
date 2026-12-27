using UnityEngine;
using UnityEngine.UI;

public class AudioVolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioSettingsSO settings;
    [SerializeField] private VolumeType volumeType;
    [SerializeField] private Slider slider;

    public enum VolumeType
    {
        Master,
        Music,
        SFX
    }

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        // synchro valeur au démarrage
        slider.value = GetCurrentValue();

        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        SetValue(value);
        settings.NotifyChanged();
    }

    private float GetCurrentValue()
    {
        return volumeType switch
        {
            VolumeType.Master => settings.Master,
            VolumeType.Music => settings.Music,
            VolumeType.SFX => settings.SFX,
            _ => 1f
        };
    }

    private void SetValue(float value)
    {
        switch (volumeType)
        {
            case VolumeType.Master:
                settings.Master = value;
                break;
            case VolumeType.Music:
                settings.Music = value;
                break;
            case VolumeType.SFX:
                settings.SFX = value;
                break;
        }
    }
}
