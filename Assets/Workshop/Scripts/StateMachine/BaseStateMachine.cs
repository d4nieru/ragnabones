using UnityEngine;

public class BaseStateMachine : MonoBehaviour
{
    protected BaseState CurrentState;
    public void SwitchState(BaseState state)
    {
        CurrentState?.Exit();
        CurrentState = state;
        CurrentState?.Enter();
    }

    private void Update()
    {
        CurrentState?.Tick();
    }
}
