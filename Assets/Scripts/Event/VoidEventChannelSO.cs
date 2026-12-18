using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "VoidEventChannelSO", menuName = "Scriptable Objects/VoidEventChannelSO")]
public class VoidEventChannelSO : ScriptableObject
{
    public UnityAction<int> OnEventRaised;
    public void RaisedEvent(int id)
    {
        OnEventRaised?.Invoke(id);
    }
}
