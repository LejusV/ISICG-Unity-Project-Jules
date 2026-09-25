using TMPro;
using UnityEngine;

public class UIHealthDisplay : MonoBehaviour
{
    [Header("Event Channels (Input)")]
    [SerializeField] private IntEventChannelSO _onHealthChangedChannel;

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

    void UpdateHealthDisplay(int currentHealth)
    {
        _healthText.text = $"PV : {currentHealth}";
    }
}
