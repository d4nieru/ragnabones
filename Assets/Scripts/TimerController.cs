using UnityEngine;

public class TimerController : MonoBehaviour
{
 
 [SerializeField] float timeLimit = 60f;
 [SerializeField] SO_FloatVariable timeVariable;


private void Start()
 {
     timeVariable.SetValue(timeLimit);
 }
 
 private void Update()
 {
     timeLimit -= Time.deltaTime;
     timeVariable.SetValue(timeLimit);
 } 
}
