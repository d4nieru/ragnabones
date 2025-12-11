using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponEvent", menuName = "Scriptable Objects/WeaponEvent")]
public class WeaponEvent : ScriptableObject
{
    public event Action<WeaponData> OnEventRaised;

    public void Raise(WeaponData weaponData)
    {
        OnEventRaised?.Invoke(weaponData);
    }
}
