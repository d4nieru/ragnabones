using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "CheckpointEvent", menuName = "Scriptable Objects/CheckpointEvent")]
public class CheckpointEvent : ScriptableObject
{
    private UnityEvent<Transform> listeners = new();

    public void Raise(Transform checkpoint)
    {
        listeners.Invoke(checkpoint);
    }

    public void Register(UnityAction<Transform> listener)
    {
        listeners.AddListener(listener);
    }

    public void Unregister(UnityAction<Transform> listener)
    {
        listeners.RemoveListener(listener);
    }
}
