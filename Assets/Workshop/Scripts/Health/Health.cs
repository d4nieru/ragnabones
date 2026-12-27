using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour, IDamageable<int>
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    public UnityAction<int, int> OnHealthChanged;
    public UnityEvent<int> OnDamaged;
    public UnityEvent OnDead;
    public event Action OnDie;

    private void Awake()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void Damage(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        OnDamaged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            OnDead?.Invoke();
            OnDie?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public int GetHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;

    public void SetMaxHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

#if UNITY_EDITOR
    [ContextMenu("Take Damage")]
    private void TakeDamageTest()
    {
        Damage(50);
    }

#endif

}
