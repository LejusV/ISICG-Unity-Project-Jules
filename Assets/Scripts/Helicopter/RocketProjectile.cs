
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RocketProjectile : MonoBehaviour
{
    [Header("Rocket")]
    [SerializeField] private float speed = 400f;
    [SerializeField] private float lifetime = 8f;

    [Header("Explosion")]
    [SerializeField] private float explosionRadius = 8f;
    [SerializeField] private float explosionForce = 150f;
    [SerializeField] private float upwardModifier = 50f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    [Header("Events")]
    [SerializeField] private int explosionEventChannelId;
    [SerializeField] private Vector3EventChannelSO explosionEventChannel;

    private Rigidbody rb;
    private bool exploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction, Vector3 inheritedVelocity)
    {
        rb.linearVelocity = direction.normalized * speed + inheritedVelocity;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded)
            return;
        // Only explode when hitting the train or the environment.
        if (collision.collider.CompareTag("Player"))
            return;
        if (collision.collider.CompareTag("Helicopter"))
            return;
        Vector3 impactPoint = collision.GetContact(0).point;
        if (collision.collider.TryGetComponent<TrainController>(out TrainController train))
        Explode(impactPoint, train);
    }

    private void Explode(Vector3 impactPoint, TrainController train)
    {
        exploded = true;
        if (explosionPrefab != null)
        {
            GameObject go = Instantiate(explosionPrefab, impactPoint, Quaternion.identity);
            if (train != null)
            {
                go.transform.SetParent(train.transform, true);
                go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            }
        }
        explosionEventChannel.RaisedEvent(explosionEventChannelId, impactPoint);
        Collider[] colliders = Physics.OverlapSphere(impactPoint, explosionRadius, playerLayer);

        foreach (Collider col in colliders)
        {
            Rigidbody playerRb = col.attachedRigidbody;
            if (playerRb != null && !playerRb.isKinematic)
            {
                Vector3 pushDirection = playerRb.position - impactPoint;
                pushDirection.y = 0f;

                if (pushDirection.sqrMagnitude > 0.001f)
                {
                    pushDirection.Normalize();
                    Vector3 pushVelocity = pushDirection * explosionForce + Vector3.up * upwardModifier;
                    playerRb.AddForce( pushVelocity, ForceMode.VelocityChange);
                }
            }
        }

        Destroy(gameObject);
    }
}
