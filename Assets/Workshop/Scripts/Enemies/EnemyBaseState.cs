using UnityEngine;

public abstract class EnemyBaseState : BaseState
{
    protected EnemyStateMachine stateMachine;
    public EnemyBaseState(EnemyStateMachine stateMachine)
    {
       this.stateMachine = stateMachine;
    }

    protected bool CanSeePlayer()
    {
        return stateMachine.FieldOfView.CanSeePlayer();
    }

    protected void ChasePlayerIfSeen()
    {
        if(CanSeePlayer())
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }
    /// <summary>
    /// Set the animator blend tree parameter
    /// </summary>
    protected void SetAnimatorSpeedParameter()
    {
        stateMachine.Animator.SetFloat("Speed", stateMachine.Agent.velocity.magnitude);
        Debug.Log(stateMachine.Agent.velocity.magnitude);
    }
}
