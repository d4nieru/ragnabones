using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    public EnemyIdleState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Enters idle state", stateMachine);
        stateMachine.Health.OnDamaged.AddListener(OnDamaged);
    }

    public override void Exit()
    {
        stateMachine.Health.OnDamaged.RemoveListener(OnDamaged);
    }

    public override void Tick()
    {
        ChasePlayerIfSeen();
    }

    private void OnDamaged(int value)
    {
        stateMachine.SwitchState(new EnemyChaseState(stateMachine));
    }
}
