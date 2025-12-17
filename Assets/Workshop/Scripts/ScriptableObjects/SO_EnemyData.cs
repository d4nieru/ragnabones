using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData", order = 1)]
public class SO_EnemyData : ScriptableObject
{
    public string Name = "Bot";
    [Range(0, 1), Tooltip("Probability of roaming at start")] public float RoamingChance = 0.5f;
    public float RoamingSpeed = 1;
    public float RoamingRange = 5;
    public float ChaseSpeed = 3;
    /*public float AttackRange = 1;
    public float AttackSpeed = 3;
    public float Damage = 10;*/
}
