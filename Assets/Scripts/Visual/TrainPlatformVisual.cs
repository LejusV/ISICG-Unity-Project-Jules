
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TrainPlatformVisual : MonoBehaviour
{
    [SerializeField] private Material platformMaterial;

    private GameObject visual;

    private Material runtimeMaterial;
    private float baseIntensity = 3f;

    private void Awake()
    {
        BoxCollider[] boxes = GetComponents<BoxCollider>();

        foreach (BoxCollider box in boxes)
        {
            // Create the visual platform.
            visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Platform Glow";

            // Remove its collider: this is visual only.
            Destroy(visual.GetComponent<BoxCollider>());

            // Parent it to the collider's GameObject.
            visual.transform.SetParent(transform, false);

            // Match the BoxCollider exactly.
            visual.transform.SetLocalPositionAndRotation(box.center, Quaternion.identity);
            visual.transform.localScale = box.size;

            // Apply the glow material.
            visual.GetComponent<MeshRenderer>().sharedMaterial =
                platformMaterial;

            // Keep it independent of shadows.
            MeshRenderer renderer = visual.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }

    private void OnDestroy()
    {
        if (visual != null)
            Destroy(visual);
    }
}
