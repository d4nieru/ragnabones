using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerWeaponHandler : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference lightAttackAction;
    [SerializeField] private InputActionReference mediumAttackAction;

    [Header("Weapon")]
    [SerializeField] private WeaponEvent OnWeaponPickedUp;
    [SerializeField] private WeaponData currentWeapon;

    [SerializeField] private Animator animator;

    [SerializeField] private CinemachineCamera cameraShake;

    private CameraShakeController cameraShakeController;

    [Range(0, 360)]
    public float angle = 90f;

    public float radius;

    [SerializeField] private LayerMask targetMask;

    private float attackCooldownTimer;

    private void OnEnable()
    {
        lightAttackAction.action.performed += LightAttack;
        mediumAttackAction.action.performed += MediumAttack;

        //WeaponEvents.OnWeaponPickedUp += EquipWeapon;
        OnWeaponPickedUp.OnEventRaised += EquipWeapon;

        lightAttackAction.action.Enable();
        mediumAttackAction.action.Enable();
    }

    private void OnDisable()
    {
        lightAttackAction.action.started -= LightAttack;
        mediumAttackAction.action.started -= MediumAttack;

        //WeaponEvents.OnWeaponPickedUp -= EquipWeapon;
        OnWeaponPickedUp.OnEventRaised -= EquipWeapon;

        lightAttackAction.action.Disable();
        mediumAttackAction.action.Disable();
    }

    private void Start()
    {
        cameraShakeController = cameraShake.GetComponent<CameraShakeController>();
    }
    private void Update()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    private void LightAttack(InputAction.CallbackContext ctx)
    {
        if (currentWeapon != null)
        {
            animator.SetTrigger("Attack");

            //TryAttack(currentWeapon);

            Debug.Log("Light attack has been done");
        }
        else
        {
            Debug.Log("NO ITEM : Light attack has been done");
        }
    }

    private void MediumAttack(InputAction.CallbackContext ctx)
    {
        if (currentWeapon != null)
        {
            animator.SetTrigger("SecondAttack");
            
            //TrySecondAttack(currentWeapon);
            
            Debug.Log("Medium attack has been done");
        }
        else
        {
            Debug.Log("NO ITEM : Medium attack has been done");
        }
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
        radius = newWeapon.attackRange;
        Debug.Log("Weapon equipped: " + newWeapon.weaponName);
    }

    public void PlayerAttack()
    {
        TryAttack(currentWeapon);
    }

    private void TryAttack(WeaponData weaponData)
    {
        if (attackCooldownTimer > 0f) return;

        // Reset du cooldown
        attackCooldownTimer = weaponData.attackRate;

        if (weaponData.isMelee)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, weaponData.attackRange, targetMask);

            foreach (var hit in hits)
            {
                Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;

                if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
                {
                    //float distanceToTarget = Vector3.Distance(transform.position, hit.transform.position);
                    
                    if (hit.TryGetComponent(out IDamageable<int> damageable))
                    {
                        Debug.Log($"Hit : {hit.name} | degat de l'épée : -{weaponData.damage}");
                        cameraShakeController.ShakeDefault();
                        damageable.Damage(weaponData.damage);
                    }

                    if (hit.TryGetComponent(out IKnockbackable knockbackable))
                    {
                        knockbackable.ApplyKnockback(directionToTarget, weaponData.knockbackForce);
                    }
                }
                else
                {
                    Debug.Log("Il y avait aucun monstre à l'horizon..");
                }
            }
        }
    }

    public void PlayerSecondAttack()
    {
        TrySecondAttack(currentWeapon);
    }

    private void TrySecondAttack(WeaponData weaponData)
    {
        if (attackCooldownTimer > 0f) return;

        // Reset du cooldown
        attackCooldownTimer = weaponData.attackRate + 1f;

        if (weaponData.isMelee)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, weaponData.attackRange, targetMask);

            foreach (var hit in hits)
            {
                Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;

                if (Vector3.Angle(transform.forward, directionToTarget) < 110 / 2)
                {
                    //float distanceToTarget = Vector3.Distance(transform.position, hit.transform.position);

                    if (hit.TryGetComponent(out IDamageable<int> damageable))
                    {
                        Debug.Log($"Hit : {hit.name} | degat de l'épée : -{weaponData.damage}");
                        cameraShakeController.ShakeDefault();
                        damageable.Damage(weaponData.damage * weaponData.damageMultiplier);
                    }

                    if (hit.TryGetComponent(out IKnockbackable knockbackable))
                    {
                        knockbackable.ApplyKnockback(directionToTarget, weaponData.knockbackForce);
                    }
                }
                else
                {
                    Debug.Log("Il y avait aucun monstre à l'horizon..");
                }
            }
        }
    }
}
