using UnityEngine;
using TMPro;
using System;

public class UIFloatToText : MonoBehaviour
{
   [SerializeField] SO_FloatVariable floatVariable;
   [SerializeField] TextMeshProUGUI text;

    private void OnEnable()
    {
        text.text = floatVariable.Value.ToString("N2");
        floatVariable.OnValueChanged += OnFloatValueChanged;
    }

    private void OnFloatValueChanged(float value)
    {
        text.text = $"Timer : {floatVariable.Value.ToString("N2")}";
    }

    private void OnDisable()
    {
        floatVariable.OnValueChanged -= OnFloatValueChanged;
    }
}
