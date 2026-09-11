using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform cameraTarget;
    public float positionLerpFactor = 0.01f;
    public float rotationLerpFactor = 0.01f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, cameraTarget.position, positionLerpFactor);
        transform.rotation = Quaternion.Lerp(transform.rotation, cameraTarget.rotation, rotationLerpFactor);
    }
}
