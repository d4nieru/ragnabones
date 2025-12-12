using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    public EnemyIdleState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Enters idle state", stateMachine);
    }

    public override void Exit()
    {
    }

    public override void Tick()
    {
        ChasePlayerIfSeen();
    }
}
