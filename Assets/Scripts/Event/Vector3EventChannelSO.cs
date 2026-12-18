using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Vector3EventChannelSO", menuName = "Scriptable Objects/Vector3EventChannelSO")]
public class Vector3EventChannelSO : ScriptableObject
{
    public UnityAction<int, Vector3> OnEventRaised;
    public void RaisedEvent(int id, Vector3 value)
    {
        OnEventRaised?.Invoke(id, value);
    }
}
