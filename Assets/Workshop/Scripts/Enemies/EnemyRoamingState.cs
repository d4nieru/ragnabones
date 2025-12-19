using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class EnemyRoamingState : EnemyBaseState
{
    float roamingTestValue;
    public EnemyRoamingState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Enters roaming state", stateMachine);

        stateMachine.Agent.speed = stateMachine.EnemyData.RoamingSpeed;

        roamingTestValue = Random.Range(0f, 1f);

        // Bail early if not roaming and go Idle
        if(roamingTestValue < stateMachine.EnemyData.RoamingChance)
        {
            Debug.Log("Roaming probability not filled, entering Idle state", stateMachine);
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
        }

        stateMachine.Health.OnDamaged.AddListener(OnDamaged);
    }

    public override void Exit()
    {
        stateMachine.Health.OnDamaged.RemoveListener(OnDamaged);
    }

    public override void Tick()
    {
        SetAnimatorSpeedParameter();
        ChasePlayerIfSeen();

        if(!stateMachine.Agent.hasPath)
        {
            Vector2 randomInCircle = Random.insideUnitCircle * stateMachine.EnemyData.RoamingRange;
            Vector3 randomPosition = stateMachine.transform.position + new Vector3(randomInCircle.x, 0, randomInCircle.y);
            Debug.Log("Find a random path", stateMachine);

            if(NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, Mathf.Infinity, NavMesh.AllAreas))
            {
                stateMachine.Agent.SetDestination(hit.position);
                Debug.Log("Go to random Path", stateMachine);
            }
        }
    }

    private void OnDamaged(int value)
    {
        stateMachine.SwitchState(new EnemyChaseState(stateMachine));
    }
}
