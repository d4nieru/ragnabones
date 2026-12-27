using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/Void Event")]
public class VoidEventSO : ScriptableObject
{
    public UnityAction OnEventRaised;

    public void Raise()
    {
        Debug.Log("VoidEvent Raised");
        OnEventRaised?.Invoke();
    }
}
