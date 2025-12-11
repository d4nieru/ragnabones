using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Health : MonoBehaviour, IDamageable<int>, IKillable
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _minHealth;
    [SerializeField] private int _currentHealth;
    private int _defaultHealth = 50;
    public int CurrentHealth => _currentHealth;

    #region Setup

    private void Start()
    {
        _maxHealth = SetDefaultMaxHealth(_maxHealth);
        _currentHealth = _maxHealth;
    }

    private int SetDefaultMaxHealth(int currentMaxVal)
    {
        if (currentMaxVal > 0)
        {
            return currentMaxVal;
        }
        else
        {
            return _defaultHealth;
        }
    }
    #endregion

    public void Damage(int damageAmount)
    {
        _currentHealth -= damageAmount;
        if(_currentHealth < _minHealth)
        {
            Kill();
        }
    }

    public void Kill()
    {
       if(this.gameObject.CompareTag("Player") != false)
        {
            Debug.Log("Player Dead");
            Camera.main.transform.parent = null;
        }
        Destroy(this.gameObject);
    }
}
