using UnityEngine;

public class EnemyDeadState : EnemyBaseState
{
    public EnemyDeadState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        stateMachine.Animator.SetBool("isDead", true);
        stateMachine.capsuleCollider.enabled = false;
    }

    public override void Exit()
    {
    }

    public override void Tick()
    {
    }
}
