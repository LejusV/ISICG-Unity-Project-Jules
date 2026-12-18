
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.Rendering;
using Unity.Mathematics;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class SplineTrackRenderer : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] private SplineContainer splineContainer;

    [Header("Track Settings")]
    [SerializeField, Min(0.01f)] private float trackWidth = 1f;
    [SerializeField] private float surfaceOffset = -20f;

    [Header("Adaptive Resolution")]
    [SerializeField, Range(0.1f, 10f)] private float sampleSpacing = 0.5f;
    [SerializeField, Range(0.1f, 15f)] private float maxAnglePerSegment = 2f;

    [Header("Texture")]
    [SerializeField, Min(0.01f)] private float textureRepeatLength = 2f;

    private Mesh generatedMesh;

    private void Awake()
    {
        GenerateTrack();
    }

    [ContextMenu("Generate Track")]
    public void GenerateTrack()
    {
        if (splineContainer == null)
        {
            Debug.LogWarning("No SplineContainer assigned.", this);
            return;
        }

        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (generatedMesh != null)
        {
            if (Application.isPlaying) Destroy(generatedMesh);
            else DestroyImmediate(generatedMesh);
        }

        List<float> parameters = new() { 0f };
        Vector3 previousPosition = splineContainer.EvaluatePosition(0f);
        float3 previousTangent = math.normalize(splineContainer.EvaluateTangent(0f));

        const int probeCount = 1000;

        for (int i = 1; i <= probeCount; i++)
        {
            float t = (float)i / probeCount;
            Vector3 position = splineContainer.EvaluatePosition(t);
            float3 tangent = math.normalize(splineContainer.EvaluateTangent(t));
            float distance = Vector3.Distance(previousPosition, position);
            float angle = Vector3.Angle(previousTangent, tangent);

            if (distance >= sampleSpacing || angle >= maxAnglePerSegment || i == probeCount) parameters.Add(t);

            previousPosition = position;
            previousTangent = tangent;
        }

        int segments = parameters.Count - 1;
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[segments * 6];

        float totalDistance = 0f;
        Vector3 lastPosition = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float t = parameters[i];
            Vector3 position = splineContainer.EvaluatePosition(t);
            Vector3 tangent = math.normalize(splineContainer.EvaluateTangent(t));
            Vector3 up = math.normalize(splineContainer.EvaluateUpVector(t));
            Vector3 side = Vector3.Cross(up, tangent).normalized;

            position += up * surfaceOffset;

            if (i > 0) totalDistance += Vector3.Distance(lastPosition, position);

            Vector3 left = position - 0.5f * trackWidth * side;
            Vector3 right = position + 0.5f * trackWidth * side;
            int index = i * 2;

            vertices[index] = transform.InverseTransformPoint(left);
            vertices[index + 1] = transform.InverseTransformPoint(right);

            float v = totalDistance / textureRepeatLength;
            uvs[index] = new Vector2(0f, v);
            uvs[index + 1] = new Vector2(1f, v);

            lastPosition = position;
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 6;
            int current = i * 2;
            int next = current + 2;

            triangles[index] = current;
            triangles[index + 1] = next;
            triangles[index + 2] = current + 1;
            triangles[index + 3] = current + 1;
            triangles[index + 4] = next;
            triangles[index + 5] = next + 1;
        }

        generatedMesh = new Mesh();
        generatedMesh.name = "Generated Spline Track";

        if (vertices.Length > 65535) generatedMesh.indexFormat = IndexFormat.UInt32;

        generatedMesh.vertices = vertices;
        generatedMesh.triangles = triangles;
        generatedMesh.uv = uvs;

        generatedMesh.RecalculateNormals();
        generatedMesh.RecalculateBounds();

        meshFilter.sharedMesh = generatedMesh;
    }

    private void OnDestroy()
    {
        if (generatedMesh != null) Destroy(generatedMesh);
    }
}
