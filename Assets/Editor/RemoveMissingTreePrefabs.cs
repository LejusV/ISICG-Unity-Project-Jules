
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class RemoveMissingTerrainTrees
{
    [MenuItem("Tools/Terrain/Remove Missing Tree Prefabs")]
    private static void RemoveMissingTrees()
    {
        if (!EditorUtility.DisplayDialog("Clean Terrain Trees", "This will remove missing tree prefab references from every TerrainData asset in the project. Make a backup first. Continue?", "Remove", "Cancel")) return;

        string[] guids = AssetDatabase.FindAssets("t:TerrainData");
        int cleanedTerrains = 0;
        int removedPrototypes = 0;
        int removedInstances = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null) continue;

            TreePrototype[] oldPrototypes = data.treePrototypes;
            List<TreePrototype> newPrototypes = new();
            int[] indexMap = new int[oldPrototypes.Length];
            bool changed = false;

            for (int i = 0; i < oldPrototypes.Length; i++)
            {
                if (oldPrototypes[i].prefab == null)
                {
                    indexMap[i] = -1;
                    removedPrototypes++;
                    changed = true;
                }
                else
                {
                    indexMap[i] = newPrototypes.Count;
                    newPrototypes.Add(oldPrototypes[i]);
                }
            }

            if (!changed) continue;

            List<TreeInstance> newInstances = new();
            foreach (TreeInstance tree in data.treeInstances)
            {
                if (tree.prototypeIndex < 0 || tree.prototypeIndex >= indexMap.Length || indexMap[tree.prototypeIndex] == -1)
                {
                    removedInstances++;
                    continue;
                }

                TreeInstance updatedTree = tree;
                updatedTree.prototypeIndex = indexMap[tree.prototypeIndex];
                newInstances.Add(updatedTree);
            }

            Undo.RegisterCompleteObjectUndo(data, "Remove Missing Terrain Trees");
            data.treePrototypes = newPrototypes.ToArray();
            data.SetTreeInstances(newInstances.ToArray(), false);
            EditorUtility.SetDirty(data);
            cleanedTerrains++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Terrain cleanup complete. Cleaned {cleanedTerrains} TerrainData assets, removed {removedPrototypes} missing prototypes and {removedInstances} tree instances.");
        EditorUtility.DisplayDialog("Cleanup Complete", $"Cleaned {cleanedTerrains} TerrainData assets.\nRemoved {removedPrototypes} missing prototypes.\nRemoved {removedInstances} tree instances.", "OK");
    }
}
