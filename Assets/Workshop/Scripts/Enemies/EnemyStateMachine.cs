using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStateMachine : BaseStateMachine
{
    [field: SerializeField] public NavMeshAgent Agent { get; private set; }
    [field: SerializeField] public FieldOfView FieldOfView { get; private set; }
    [field: SerializeField] public Health Health { get; private set; }
    [field:SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public SO_EnemyData EnemyData { get; private set; }

    [field: SerializeField] public WeaponHandler WeaponHandler { get; private set; }

    [field: SerializeField] public WeaponData WeaponData { get; private set; }

    [field: SerializeField] public CapsuleCollider capsuleCollider { get; private set; }



    private void Start()
    {
        SetStartingState();
    }
    private void OnEnable()
    {
        Health.OnDie += OnDie;
    }

    private void OnDisable()
    {
        Health.OnDie -= OnDie;
    }

    protected virtual void SetStartingState()
    {
        SwitchState(new EnemyRoamingState(this));
    }
    private void OnDie()
    {
        SwitchState(new EnemyDeadState(this));
    }
}
