using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    float attackTimer = 0;
    public EnemyAttackState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Enters Attack State", stateMachine);
        stateMachine.Animator.SetTrigger("Attack");

        // Add damage logic

    }

    public override void Exit()
    {
    }

    public override void Tick()
    {

        attackTimer += Time.deltaTime;
        
        if(attackTimer > stateMachine.EnemyData.AttackSpeed)
        {
            stateMachine.SwitchState(new EnemyAttackState(stateMachine));
        }


        if(Vector3.Distance(stateMachine.transform.position, stateMachine.FieldOfView.playerRef.transform.position) > stateMachine.EnemyData.AttackRange)
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }
}
