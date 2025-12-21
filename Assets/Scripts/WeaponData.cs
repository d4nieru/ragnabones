using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public int damage;
    public int damageMultiplier;
    public float attackRate;
    public int attackRange;
    public int knockbackForce;

    [Header("Optional")]
    //public GameObject projectilePrefab;
    public bool isMelee;
}
