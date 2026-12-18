
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class MassTerrainTrees : EditorWindow
{
    [SerializeField] private GameObject[] treePrefabs = new GameObject[1];

    private int treesPerTerrain = 300;
    private int seed = 12345;

    private float minScale = 0.8f;
    private float maxScale = 1.2f;
    private float maxSlope = 35f;
    private float minDistance = 3f;

    private readonly Dictionary<Vector3Int, List<Vector3>> spatialGrid = new();

    private float cellSize;

    [MenuItem("Tools/Terrain/Mass Tree Painter")]
    private static void Open()
    {
        GetWindow<MassTerrainTrees>("Mass Tree Painter");
    }

    private void OnGUI()
    {
        GUILayout.Label("Mass Terrain Tree Painter", EditorStyles.boldLabel);

        EditorGUILayout.LabelField("Tree Prefabs", EditorStyles.boldLabel);

        int newSize = Mathf.Max(0, EditorGUILayout.IntField(
            "Number of Prefabs", treePrefabs.Length));

        if (newSize != treePrefabs.Length)
            System.Array.Resize(ref treePrefabs, newSize);

        for (int i = 0; i < treePrefabs.Length; i++)
        {
            treePrefabs[i] = (GameObject)EditorGUILayout.ObjectField(
                "Tree " + (i + 1),
                treePrefabs[i],
                typeof(GameObject),
                false);
        }

        EditorGUILayout.Space(10);

        treesPerTerrain = EditorGUILayout.IntField(
            "Trees Per Terrain", treesPerTerrain);

        seed = EditorGUILayout.IntField("Random Seed", seed);

        minScale = EditorGUILayout.FloatField("Minimum Scale", minScale);
        maxScale = EditorGUILayout.FloatField("Maximum Scale", maxScale);

        maxSlope = EditorGUILayout.Slider(
            "Maximum Slope", maxSlope, 0f, 90f);

        minDistance = EditorGUILayout.FloatField(
            "Minimum Distance", minDistance);

        EditorGUILayout.HelpBox(
            "Minimum Distance is measured in world units, " +
            "between tree positions. Existing trees are also considered.",
            MessageType.Info);

        EditorGUILayout.Space(10);

        bool hasPrefabs = GetValidPrefabs().Count > 0;

        GUI.enabled = hasPrefabs;

        if (GUILayout.Button("Scatter Trees on All Terrains"))
            ScatterTrees();

        if (GUILayout.Button("Remove Selected Trees from All Terrains"))
            RemoveSelectedTrees();

        GUI.enabled = true;

        EditorGUILayout.Space(5);

        GUI.backgroundColor = new Color(1f, 0.6f, 0.6f);

        if (GUILayout.Button("REMOVE ALL TREES FROM ALL TERRAINS"))
        {
            if (EditorUtility.DisplayDialog(
                "Remove all trees?",
                "This removes every painted tree from all active Terrains.",
                "Remove All", "Cancel"))
            {
                RemoveAllTrees();
            }
        }

        GUI.backgroundColor = Color.white;
    }

    private List<GameObject> GetValidPrefabs()
    {
        List<GameObject> result = new();

        foreach (GameObject prefab in treePrefabs)
        {
            if (prefab != null && !result.Contains(prefab))
                result.Add(prefab);
        }

        return result;
    }

    private Terrain[] GetTerrains()
    {
        return Terrain.activeTerrains;
    }

    private int GetOrAddPrototype(TerrainData data, GameObject prefab)
    {
        TreePrototype[] prototypes = data.treePrototypes;

        for (int i = 0; i < prototypes.Length; i++)
        {
            if (prototypes[i].prefab == prefab)
                return i;
        }

        System.Array.Resize(ref prototypes, prototypes.Length + 1);

        prototypes[prototypes.Length - 1] = new TreePrototype
        {
            prefab = prefab
        };

        data.treePrototypes = prototypes;

        EditorUtility.SetDirty(data);

        return prototypes.Length - 1;
    }

    // Spatial grid keeps spacing checks efficient.
    private Vector3Int GetCell(Vector3 position)
    {
        return new Vector3Int(
            Mathf.FloorToInt(position.x / cellSize),
            Mathf.FloorToInt(position.y / cellSize),
            Mathf.FloorToInt(position.z / cellSize));
    }

    private void AddPosition(Vector3 position)
    {
        Vector3Int cell = GetCell(position);

        if (!spatialGrid.TryGetValue(cell, out List<Vector3> positions))
        {
            positions = new List<Vector3>();
            spatialGrid.Add(cell, positions);
        }

        positions.Add(position);
    }

    private bool IsPositionFree(Vector3 position)
    {
        Vector3Int cell = GetCell(position);
        float minDistanceSquared = minDistance * minDistance;

        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                {
                    Vector3Int neighbour = cell + new Vector3Int(x, y, z);

                    if (!spatialGrid.TryGetValue(neighbour, out List<Vector3> positions))
                        continue;

                    foreach (Vector3 existing in positions)
                    {
                        if ((existing - position).sqrMagnitude < minDistanceSquared)
                            return false;
                    }
                }

        return true;
    }

    private void ScatterTrees()
    {
        List<GameObject> prefabs = GetValidPrefabs();

        if (prefabs.Count == 0 || minDistance <= 0f)
            return;

        Terrain[] terrains = GetTerrains();

        spatialGrid.Clear();
        cellSize = minDistance;

        // First register every existing tree on every Terrain.
        // This also prevents overlap across neighbouring Terrain tiles.
        foreach (Terrain terrain in terrains)
        {
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            foreach (TreeInstance tree in data.treeInstances)
            {
                Vector3 localPosition = new Vector3(
                    tree.position.x * data.size.x,
                    tree.position.y * data.size.y,
                    tree.position.z * data.size.z);

                Vector3 worldPosition =
                    terrain.transform.TransformPoint(localPosition);

                AddPosition(worldPosition);
            }
        }

        int totalPlaced = 0;

        foreach (Terrain terrain in terrains)
        {
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            Undo.RegisterCompleteObjectUndo(data, "Scatter Trees");

            Dictionary<GameObject, int> prototypeIndices = new();

            foreach (GameObject prefab in prefabs)
            {
                prototypeIndices[prefab] =
                    GetOrAddPrototype(data, prefab);
            }

            List<TreeInstance> instances =
                new List<TreeInstance>(data.treeInstances);

            System.Random random = new System.Random(
                seed + (int)EntityId.ToULong(terrain.GetEntityId()));

            int placed = 0;
            int attempts = 0;
            int maxAttempts = treesPerTerrain * 100;

            while (placed < treesPerTerrain && attempts < maxAttempts)
            {
                attempts++;

                float x = (float)random.NextDouble();
                float z = (float)random.NextDouble();

                Vector3 normal = data.GetInterpolatedNormal(x, z);

                if (Vector3.Angle(normal, Vector3.up) > maxSlope)
                    continue;

                float height =
                    data.GetInterpolatedHeight(x, z) / data.size.y;

                Vector3 localPosition = new Vector3(
                    x * data.size.x,
                    height * data.size.y,
                    z * data.size.z);

                Vector3 worldPosition =
                    terrain.transform.TransformPoint(localPosition);

                if (!IsPositionFree(worldPosition))
                    continue;

                GameObject selectedPrefab =
                    prefabs[random.Next(prefabs.Count)];

                float width = Mathf.Lerp(
                    minScale, maxScale,
                    (float)random.NextDouble());

                float heightScale = Mathf.Lerp(
                    minScale, maxScale,
                    (float)random.NextDouble());

                TreeInstance tree = new TreeInstance
                {
                    position = new Vector3(x, height, z),
                    prototypeIndex = prototypeIndices[selectedPrefab],
                    widthScale = width,
                    heightScale = heightScale,
                    rotation = (float)random.NextDouble() * Mathf.PI * 2f,
                    color = Color.white,
                    lightmapColor = Color.white
                };

                instances.Add(tree);

                // Reserve this position immediately so the next tree
                // cannot be placed too close to it.
                AddPosition(worldPosition);

                placed++;
                totalPlaced++;
            }

            data.SetTreeInstances(instances.ToArray(), true);
            EditorUtility.SetDirty(data);

            Debug.Log(
                $"Placed {placed}/{treesPerTerrain} trees on {terrain.name}.");
        }

        Debug.Log($"Total new trees placed: {totalPlaced}");
    }

    private void RemoveSelectedTrees()
    {
        List<GameObject> prefabs = GetValidPrefabs();

        if (prefabs.Count == 0) return;

        foreach (Terrain terrain in GetTerrains())
        {
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            TreePrototype[] prototypes = data.treePrototypes;

            HashSet<int> indices = new();

            for (int i = 0; i < prototypes.Length; i++)
            {
                if (prefabs.Contains(prototypes[i].prefab))
                    indices.Add(i);
            }

            if (indices.Count == 0) continue;

            Undo.RegisterCompleteObjectUndo(
                data, "Remove Selected Trees");

            List<TreeInstance> remaining = new();

            foreach (TreeInstance tree in data.treeInstances)
            {
                if (!indices.Contains(tree.prototypeIndex))
                    remaining.Add(tree);
            }

            data.SetTreeInstances(remaining.ToArray(), true);
            EditorUtility.SetDirty(data);
        }

        Debug.Log("Selected tree instances removed from all Terrains.");
    }

    private void RemoveAllTrees()
    {
        foreach (Terrain terrain in GetTerrains())
        {
            TerrainData data = terrain.terrainData;
            if (data == null) continue;

            Undo.RegisterCompleteObjectUndo(data, "Remove All Trees");

            data.SetTreeInstances(new TreeInstance[0], true);
            EditorUtility.SetDirty(data);
        }

        Debug.Log("All tree instances removed.");
    }
}
