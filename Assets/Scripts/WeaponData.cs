using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float damage;
    public float attackRate;
    public float attackRange;

    [Header("Optional")]
    //public GameObject projectilePrefab;
    public bool isMelee;
}
