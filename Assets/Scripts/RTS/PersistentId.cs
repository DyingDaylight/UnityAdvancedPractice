using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PersistentId : MonoBehaviour
{
    [SerializeField] private string id;

    public string Id => id;
    
#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;
        
        if (!gameObject.scene.IsValid())
            return;
        
        if (UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(gameObject) != null)
            return;
        
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString("N");
    }
    
    [ContextMenu("Regenerate ID")]
    private void RegenerateId()
    {
        UnityEditor.Undo.RecordObject(this, "Regenerate Persistent ID");

        id = Guid.NewGuid().ToString("N");

        UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}