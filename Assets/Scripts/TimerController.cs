using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;


public class TimerController : MonoBehaviour
{
 
    [SerializeField] SO_FloatVariable timeVariable;

    [SerializeField] SO_IntVariable killCountVariable;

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

            SceneManager.LoadScene(0);

            timeVariable.SetValue(300);

            killCountVariable.SetValue(0);
        }
    } 
}
