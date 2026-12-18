using UnityEngine;
using UnityEngine.Splines;

public class TrainController : MonoBehaviour
{
    public static float UpwardCollisionThreshold = 0.95f;

    private SplineAnimate _animate;
    private Vector3 _previousPosition;
    private Quaternion _previousRotation;
    private Vector3 _linearVelocity;
    private Vector3 _angularVelocity;

    public bool isPlayerTrain = false;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animate = GetComponent<SplineAnimate>();

        _previousPosition = transform.position;
        _previousRotation = transform.rotation;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        _linearVelocity = (transform.position - _previousPosition) / dt;

        Quaternion deltaRotation = transform.rotation * Quaternion.Inverse(_previousRotation);

        deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);

        if (angle > 180f)
            angle -= 360f;

        _angularVelocity = axis.normalized * (angle * Mathf.Deg2Rad / dt);

        _previousPosition = transform.position;
        _previousRotation = transform.rotation;
    }

    public Vector3 GetPointVelocity(Vector3 worldPosition)
    {
        Vector3 radius = worldPosition - transform.position;

        return _linearVelocity +
               Vector3.Cross(_angularVelocity, radius);
    }
}
