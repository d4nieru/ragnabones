using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour, IDamageable<int>
{
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int maxHealth = 100;

    [SerializeField] private bool InitializeLife = true;

    public UnityEvent<int> InitializeEvent;

    public UnityEvent<int> OnDamaged;
    public UnityEvent OnDead;

    public event Action OnDie;

    private void Awake()
    {
        if (InitializeLife == true)
        {
            currentHealth = maxHealth;
        }
    }

    private void OnEnable()
    {
        InitializeEvent?.Invoke(currentHealth);
    }

    
    public void Damage(int amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);

        OnDamaged?.Invoke(currentHealth);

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
