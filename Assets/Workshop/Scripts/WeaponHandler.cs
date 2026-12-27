using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [SerializeField] private float angle = 90f;

    [SerializeField] private LayerMask targetMask;
    public void TryAttack(WeaponData weaponData)
    {
        if (weaponData.isMelee)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, weaponData.attackRange, targetMask);

            foreach (var hit in hits)
            {
                Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;

                if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
                {
                    //float distanceToTarget = Vector3.Distance(transform.position, hit.transform.position);
                    
                    if (hit.TryGetComponent<IDamageable<int>>(out var damageable))
                    {
                        Debug.Log($"Hit : {hit.name} | degat de l'épée : -{weaponData.damage}");
                        damageable.Damage(weaponData.damage);
                        if (hit.TryGetComponent<IKnockbackable>(out var knockbackable))
                        {
                            knockbackable.ApplyKnockback(directionToTarget, weaponData.knockbackForce);
                        }
                    }
                }
                else
                {
                    Debug.Log("Il y a personne à l'horizon..");
                }
            }
        }
    }
}
