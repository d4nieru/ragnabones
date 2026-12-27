using UnityEngine;

public class EnemyChaseState : EnemyBaseState
{
    public EnemyChaseState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        stateMachine.Agent.speed = stateMachine.EnemyData.ChaseSpeed;
    }

    public override void Exit()
    {
    }

    public override void Tick()
    {
        stateMachine.Agent.SetDestination(stateMachine.FieldOfView.playerRef.transform.position);

        SetAnimatorSpeedParameter();

        if (IsInAttackRange())
        {
            stateMachine.SwitchState(new EnemyAttackState(stateMachine));
            Debug.Log("Player in attack range, switching to Attack State", stateMachine);
        }
    }

    protected bool IsInAttackRange()
    {
        float distance = Vector3.Distance(stateMachine.transform.position, stateMachine.FieldOfView.playerRef.transform.position);

        return distance <= stateMachine.WeaponData.attackRange;
    }
}
