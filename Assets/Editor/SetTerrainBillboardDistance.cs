
using UnityEngine;
using UnityEditor;

public static class SetTerrainBillboardDistance
{
    [MenuItem("Tools/Terrain/Set Billboard Start on All Terrains")]
    private static void SetBillboardDistance()
    {
        // Change this value to the distance you want.
        float distance = 1500f;

        Terrain[] terrains = Terrain.activeTerrains;

        if (terrains.Length == 0)
        {
            Debug.LogWarning("No active Terrains found.");
            return;
        }

        Undo.RecordObjects(terrains, "Set Terrain Billboard Start");

        foreach (Terrain terrain in terrains)
        {
            terrain.treeBillboardDistance = distance;
            terrain.treeDistance = distance * 1.2f;
            EditorUtility.SetDirty(terrain);
        }

        Debug.Log(
            $"Set Billboard Start to {distance} on {terrains.Length} Terrains."
        );
    }
}
