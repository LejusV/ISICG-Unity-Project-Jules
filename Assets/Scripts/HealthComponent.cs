using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] int currentHealth;
    [SerializeField] IntEventChannelSO healthEventChannelSO;
    [SerializeField] VoidEventChannelSO deathEventChannelSO;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthEventChannelSO?.RaisedEvent(currentHealth);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(int amount)
    {
        currentHealth -= Mathf.Clamp(amount, currentHealth - maxHealth, currentHealth);
        healthEventChannelSO?.RaisedEvent(currentHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        deathEventChannelSO?.RaisedEvent();
    }
}
