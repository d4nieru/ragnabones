using UnityEngine;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance;

    [SerializeField] private DamageText damageTextPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowDamage(int amount, Vector3 worldPosition)
    {
        DamageText text = Instantiate(
            damageTextPrefab,
            worldPosition,
            Quaternion.identity,
            transform
        );

        //Color color = isPlayer ? Color.red : Color.yellow;
        //text.Init(amount, color);
    }
}