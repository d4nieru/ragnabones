using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class Deadzone : MonoBehaviour
{
    [SerializeField] private UnityEvent OnCollide;

    void OnCollisionEnter(Collision collision)
    {
        OnCollide?.Invoke();
    }
}
