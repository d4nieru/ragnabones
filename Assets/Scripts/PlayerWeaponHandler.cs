using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponHandler : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference lightAttackAction;
    [SerializeField] private InputActionReference mediumAttackAction;

    [SerializeField] private GameObject prefabTest;

    [Header("Weapon")]
    [SerializeField] private WeaponEvent OnWeaponPickedUp;
    [SerializeField] private WeaponData currentWeapon;

    [SerializeField] private float attackFOV = 60f;

    private float attackCooldownTimer;

    private void OnEnable()
    {
        lightAttackAction.action.started += LightAttack;
        mediumAttackAction.action.started += MediumAttack;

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
            TryAttack(currentWeapon);

            Debug.Log("Light attack has been done");
        }
        Debug.Log("NO ITEM : Light attack has been done");
    }

    private void MediumAttack(InputAction.CallbackContext ctx)
    {
        if (currentWeapon != null)
        {
            Debug.Log("Medium attack has been done");
        }
        Debug.Log("NO ITEM : Medium attack has been done");
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("Weapon equipped: " + newWeapon.weaponName);
    }

    public void TryAttack(WeaponData weaponData)
    {
        //if (attackCooldownTimer > 0f) return;

        //attackCooldownTimer = weaponData.attackRate;

        //// On récupère tous les colliders dans la range
        //Collider[] hits = Physics.OverlapSphere(transform.position, weaponData.attackRange);

        //foreach (var hit in hits)
        //{
        //    // Ignore le joueur lui-même
        //    if (hit.gameObject == gameObject) continue;

        //    // Calcul angle entre direction du joueur et cible
        //    Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;
        //    float angle = Vector3.Angle(transform.forward, directionToTarget);

        //    if (angle <= attackFOV / 2f)
        //    {
        //        // Ici tu peux appliquer les dégats si le GameObject a l'interface IDamage
        //        if (hit.TryGetComponent<IDamage>(out var damageable))
        //        {
        //            damageable.TakeDamage(weaponData.damage);
        //        }
        //    }
        //}

        //if (attackCooldownTimer > 0f) return;

        //// Reset du cooldown
        //attackCooldownTimer = weaponData.attackRate;

        //Vector3 spawnPos = transform.position + transform.forward * currentWeapon.attackRange;
        //Instantiate(prefabTest, spawnPos, Quaternion.identity);
    }
}
