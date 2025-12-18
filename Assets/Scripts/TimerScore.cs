using UnityEngine;

public class TimerUp : MonoBehaviour
{
    [SerializeField] SO_FloatVariable timeVariable;

    private void Update()
    {
        timeVariable.Add(Time.deltaTime);
    }
}   
