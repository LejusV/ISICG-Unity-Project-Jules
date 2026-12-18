using TMPro;
using UnityEngine;

public class UIHealthDisplay : MonoBehaviour
{
    [Header("Event Channels (Input)")]
    [SerializeField] private IntEventChannelSO _onHealthChangedChannel;
    [SerializeField] private int _channelId;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI _healthText;

    void OnEnable()
    {
        _onHealthChangedChannel.OnEventRaised += UpdateHealthDisplay;
    }

    private void OnDisable()
    {
        _onHealthChangedChannel.OnEventRaised -= UpdateHealthDisplay;
    }

    void UpdateHealthDisplay(int id, int currentHealth)
    {
        if (id == _channelId)
        {
            _healthText.text = $"PV : {currentHealth}";
        }
    }
}
