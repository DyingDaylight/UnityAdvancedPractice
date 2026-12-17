using System.Collections.Generic;
using RTS.Units;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitCatalog", menuName = "SO/RTS/Unit Catalog", order = 0)]
public class UnitCatalog : ScriptableObject
{
    [SerializeField] private List<Unit> prefabs = new(); 
    
    public Unit GetPrefab(string typeId)
    {
        foreach (Unit prefab in prefabs)
        {
            if (prefab == null || prefab.Config == null)
                continue;
            
            if (prefab.Config.TypeId == typeId)
                return prefab;
        }
        
        return null;
    }
    
    private void OnValidate()
    {
        var ids = new HashSet<string>();

        foreach (var prefab in prefabs)
        {
            if (prefab == null)
            {
                Debug.LogWarning("UnitCatalog contains an empty prefab reference.", this);
                continue;
            }

            if (prefab.Config == null)
            {
                Debug.LogError($"{prefab.name}: UnitConfig is missing.", this);
                continue;
            }

            string id = prefab.Config.TypeId;

            if (string.IsNullOrWhiteSpace(id))
            {
                Debug.LogError($"{prefab.name}: Unit ID is missing.", this);
                continue;
            }

            if (!ids.Add(id))
            {
                Debug.LogError($"Duplicate unit ID: {id}", this);
            }
        }
    }
}