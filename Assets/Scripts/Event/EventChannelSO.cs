using UnityEngine;
using UnityEngine.Events;

public class EventChannelSO : ScriptableObject
{
    private int nextAvailableChannelId;

    public int GetNextAvailableChannelId()
    {
        return nextAvailableChannelId++;
    }
}
