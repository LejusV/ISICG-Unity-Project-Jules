using UnityEngine;

public class RocketLauncher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private Transform train;
    [SerializeField] private HelicopterController helicopter;


    [Header("Firing")]
    [SerializeField] private float minFireInterval = 4f;
    [SerializeField] private float maxFireInterval = 7f;
    [SerializeField] private float rocketSpeed = 20f;

    private float nextFireTime;

    private void Start()
    {
        ScheduleNextShot();
    }

    private void Update()
    {
        if (player == null || rocketPrefab == null || firePoint == null)
            return;

        if (Time.time >= nextFireTime)
        {
            ShootRocket();
            ScheduleNextShot();
        }
    }

    private void ScheduleNextShot()
    {
        nextFireTime = Time.time + Random.Range(minFireInterval, maxFireInterval);
    }

    private void ShootRocket()
    {
        if (train == null || firePoint == null || rocketPrefab == null)
            return;

        Vector3 targetPosition = train.position + Random.Range(-120, 120) * train.forward + Random.Range(-25, 12) * train.right;

        // Predict where the train will be when the rocket arrives.
        Vector3 trainVelocity = GetTrainVelocity();

        // Initial approximation of travel time.
        float travelTime = Vector3.Distance(firePoint.position, targetPosition) / rocketSpeed;
        targetPosition += trainVelocity * travelTime;
        Vector3 direction = (targetPosition - firePoint.position).normalized;

        GameObject rocket = Instantiate(rocketPrefab,firePoint.position, Quaternion.LookRotation(direction));
        if (rocket.TryGetComponent<RocketProjectile>(out var projectile))
        {
            projectile.Launch(direction, helicopter.Velocity);
        }
    }

    private Vector3 GetTrainVelocity()
    {
        if (train.TryGetComponent<Rigidbody>(out var trainRb))
            return trainRb.linearVelocity;

        return Vector3.zero;
    }
}
