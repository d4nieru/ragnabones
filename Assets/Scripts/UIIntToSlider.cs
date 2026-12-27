using UnityEngine;
using UnityEngine.UI;

public class UIIntToSlider : MonoBehaviour
{
    [SerializeField] private SO_IntVariable intVariable;
    [SerializeField] Slider slider;

    private void OnEnable()
    {
        slider.value = intVariable.Value;
        intVariable.OnValueChanged += OnIntValueChanged;
    }

    private void OnIntValueChanged(int value)
    {
        slider.value = intVariable.Value;
    }

    private void OnDisable()
    {
        intVariable.OnValueChanged -= OnIntValueChanged;
    }
}
