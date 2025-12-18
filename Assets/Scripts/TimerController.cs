using UnityEngine;

public class TimerController : MonoBehaviour
{
 
 [SerializeField] SO_FloatVariable timeVariable;

 private void Update()
 {
     timeVariable.SetValue(timeVariable.Value - Time.deltaTime);
 } 
}
