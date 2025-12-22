using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class Deadzone : MonoBehaviour
{
    [SerializeField] private UnityEvent OnCollide;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("TA TOUCHEEE LA ZONE");
            OnCollide?.Invoke();
        }
    }
}
