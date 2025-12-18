using UnityEngine;
using System;

public abstract class SO_Variables<T> : ScriptableObject
{
    [field:SerializeField] public T Value { get; set; }
    public event Action<T> OnValueChanged;

    public void SetValue(T value)
    {
        if (!Value.Equals(value))
        {
            Value = value;
            OnValueChanged?.Invoke(Value);
            Debug.Log("Sets new value for this scirptable", this);
        }

        else Debug.Log("Fails to set new value : same value than before", this);
    } 
}
