
using UnityEngine;

public class HelicopterController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform train;

    [Header("Movement")]
    [SerializeField] private float followDistance = 12f;
    [SerializeField] private float heightOffset = 7f;
    [SerializeField] private float sideOffset = 4f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 3f;
    public Vector3 Velocity { get; private set; }

    private Vector3 previousPosition;

    private void Start()
    {
        previousPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (train == null)
            return;

        Vector3 targetPosition = train.position - followDistance * train.forward + sideOffset * train.right + heightOffset * Vector3.up;

        Vector3 newPosition = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.fixedDeltaTime);

        transform.position = newPosition;
        Velocity = (transform.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = transform.position;
        transform.position = newPosition;
        Vector3 direction = train.position - transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up) * Quaternion.Euler(0, -90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }
}
