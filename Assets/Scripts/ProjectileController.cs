using Unity.VisualScripting;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [SerializeField] float _speed = 10f;
    Rigidbody _body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _body = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_body)
        {
            _body.linearVelocity = _speed * transform.forward;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<HealthComponent>(out var healthComponent))
        {
            Debug.Log("hit health component");
            healthComponent.TakeDamage(10);
            Destroy(this);
        }
    }
}
