using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float lifetime = 1f;

    private TextMeshProUGUI text;
    private Color startColor;
    private float timer;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        startColor = text.color;
    }

    public void Init(int damage, Color color)
    {
        text.text = damage.ToString();
        text.color = color;
        timer = lifetime;
    }

    private void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        timer -= Time.deltaTime;
        float t = timer / lifetime;

        text.color = new Color(
            text.color.r,
            text.color.g,
            text.color.b,
            t
        );

        if (timer <= 0f)
            Destroy(gameObject);
    }
}
