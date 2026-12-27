using UnityEngine;
using UnityEngine.UI;

public class UIIntToSlider : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Slider slider;

    private Health playerHealth;

    private void Awake()
    {
        playerHealth = player.GetComponent<Health>();
    }

    private void OnEnable()
    {
        slider.maxValue = playerHealth.GetMaxHealth();
        slider.value = playerHealth.GetHealth();

        playerHealth.OnHealthChanged += UpdateSlider;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateSlider;
    }

    private void UpdateSlider(int current, int max)
    {
        slider.maxValue = max;
        slider.value = current;
    }
    //[SerializeField] private GameObject player;
    //[SerializeField] private SO_IntVariable intVariable;
    //[SerializeField] Slider slider;

    //private Health playerHealth; 

    //private void Start()
    //{
    //    playerHealth = player.GetComponent<Health>();
    //}

    //private void OnEnable()
    //{
    //    //slider.value = intVariable.Value;
    //    slider.value = playerHealth.GetHealth();
    //    //intVariable.OnValueChanged += OnIntValueChanged;
    //}

    //private void OnIntValueChanged(int value)
    //{
    //    slider.value = intVariable.Value;
    //}

    //private void OnDisable()
    //{
    //    intVariable.OnValueChanged -= OnIntValueChanged;
    //}
}
