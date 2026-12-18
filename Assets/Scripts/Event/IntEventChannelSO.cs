using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "IntEventChannelSO", menuName = "Scriptable Objects/IntEventChannelSO")]
public class IntEventChannelSO : ScriptableObject
{
    public UnityAction<int, int> OnEventRaised;
    public void RaisedEvent(int id, int value)
    {
        OnEventRaised?.Invoke(id, value);
    }
}
