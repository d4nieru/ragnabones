using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    float attackTimer = 2f;
    //float cooldownBetweenAttacks = 1.5f;
    public EnemyAttackState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        //Debug.Log("Enters Attack State", stateMachine);
        attackTimer = 0f;
        stateMachine.Animator.SetTrigger("Attack");
    }

    public override void Exit()
    {
    }

    public override void Tick()
    {
        //attackTimer += Time.deltaTime;

        //if (attackTimer >= cooldownBetweenAttacks/*stateMachine.WeaponData.attackRate*/)
        //{
        //    //stateMachine.WeaponHandler.TryAttack(stateMachine.WeaponData);
        //    attackTimer = 0f;
        //}

        if (Vector3.Distance(stateMachine.transform.position, stateMachine.FieldOfView.playerRef.transform.position) > stateMachine.WeaponData.attackRange)
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }
}
