using System;
using System.Collections.Generic;
using System.IO;
using RTS.Systems;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    [SerializeField] private UnitRegistry unitRegistry;
    
    private const string SaveFileName = "save.json";
    private SaveFileStorage storage;

    private void Awake()
    {
        string filePath = Path.Combine(Application.persistentDataPath, SaveFileName);
        
        storage = new SaveFileStorage(new JsonSaveSerializer(), filePath);
        
        Debug.Log(filePath);
    }

    public void Save()
    {
        try
        {
            GameSaveData saveData = new GameSaveData()
            {
                version = GameSaveData.CurrentVersion,
                units = CollectUnitData(),
                destructibles = CollectDestructibleData()
            };
            
            storage.Save(saveData);
            
            GameLogEvents.RaiseMessageLogged("Game saved.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            GameLogEvents.RaiseMessageLogged("Failed to save game.");
        }
    }

    public void Load()
    {
        Debug.Log("Load requested");
        GameLogEvents.RaiseMessageLogged("Game loaded.");
    }

    private List<UnitSaveData> CollectUnitData()
    {
        List<UnitSaveData> units = new();

        foreach (var unit in unitRegistry.Units)
        {
            UnitSaveData unitSaveData = new UnitSaveData()
            {
                unitTypeId = unit.Config.TypeId,
                team = unit.Team,
                control = unit.Control,
                position = unit.transform.position,
                rotation = unit.transform.rotation,
                currentHealth = unit.Health.CurrentHealth
            };
            units.Add(unitSaveData);
        }
        
        return units;
    }

    private List<DestructibleSaveData> CollectDestructibleData()
    {
        List<DestructibleSaveData> destructables = new();
        HashSet<string> ids = new HashSet<string>();

        var objects = FindObjectsByType<SaveableDestructible>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (var obj in objects)
        {
            if (string.IsNullOrEmpty(obj.Id))
                throw new InvalidOperationException($"Missing persistent ID: {obj.name}");

            if (!ids.Add(obj.Id))
                throw new InvalidOperationException($"Duplicate persistent ID: {obj.Id}");

            destructables.Add(obj.CaptureState());
        }
        
        return destructables;
    }
}