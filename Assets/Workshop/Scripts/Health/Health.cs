using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageable<int>
{
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int maxHealth = 100;

    [SerializeField] UnityEvent OnDamaged;
    [SerializeField] UnityEvent OnDead;

    public event Action OnDie;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    
    public void Damage(int amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);

        OnDamaged?.Invoke();

        if (currentHealth <= 0)
        {
            OnDie?.Invoke();
            OnDead?.Invoke();
        }
    }

    public void SetMaxHealth()
    {
        currentHealth = maxHealth;
    }

#if UNITY_EDITOR
    [ContextMenu("Take Damage")]
    private void TakeDamageTest()
    {
        Damage(50);
    }

#endif

}
