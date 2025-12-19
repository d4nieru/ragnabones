using System;
using UnityEngine;
using UnityEngine.Events;

public class TimerController : MonoBehaviour
{
 
    [SerializeField] SO_FloatVariable timeVariable;

    [SerializeField] UnityEvent OnDead;

    private bool hasDeadInvoked = false;

    private void Update()
    {
        if (hasDeadInvoked) return;

        if (timeVariable.Value > 0)
        {
            timeVariable.SetValue(Mathf.Max(0f, timeVariable.Value - Time.deltaTime));
        }

        if (timeVariable.Value <= 0f && !hasDeadInvoked)
        {
            hasDeadInvoked = true;
            OnDead?.Invoke();
            this.enabled = false;
        }
    } 
}
