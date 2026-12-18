
using UnityEngine;

public class BridgeWarningTrigger : MonoBehaviour
{
    [Header("Event Channel")]
    [SerializeField] private VoidEventChannelSO bridgeWarningChannel;

    [Header("Bridge Settings")]
    [SerializeField] private int _channelID = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        bridgeWarningChannel.RaisedEvent(_channelID);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        bridgeWarningChannel.RaisedEvent(_channelID);
    }
}
