using UnityEngine;
using TMPro;

public class UIIntToText : MonoBehaviour
{
    [SerializeField] SO_IntVariable intVariable;
    [SerializeField] TextMeshProUGUI text;

    private void OnEnable()
    {
        UpdateText(intVariable.Value);
        intVariable.OnValueChanged += UpdateText;
    }

    private void UpdateText(int value)
    {
        text.text = $"Kills : {value.ToString()}";
    }

    private void OnDisable()
    {
        intVariable.OnValueChanged -= UpdateText;
    }
}
