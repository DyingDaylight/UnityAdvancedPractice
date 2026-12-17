using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PersistentIdValidator
{
    static PersistentIdValidator()
    {
        EditorSceneManager.sceneSaving += ValidateScene;
    }

    private static void ValidateScene(Scene scene, string path)
    {
        HashSet<string> ids = new();

        foreach (var root in scene.GetRootGameObjects())
        {
            var objects = root.GetComponentsInChildren<PersistentId>(true);

            foreach (var obj in objects)
            {
                if (string.IsNullOrEmpty(obj.Id))
                {
                    Debug.LogError("Missing persistent ID.", obj);
                    continue;
                }
                
                if (!ids.Add(obj.Id))
                    Debug.LogError($"Duplicate persistent ID: {obj.Id}", obj);
            }
        }
    }
}