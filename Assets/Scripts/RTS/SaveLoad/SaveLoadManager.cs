using System;
using System.Collections.Generic;
using System.IO;
using RTS.Systems;
using RTS.Units;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    private const string SaveFileName = "save";
    
    [SerializeField] private UnitRegistry unitRegistry;
    [SerializeField] private UnitCatalog unitCatalog;
    [SerializeField] private SelectionManager selectionManager;
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private Transform playerTeamRoot;
    [SerializeField] private Transform enemyTeamRoot;
    
    private SaveFileStorage storage;
    private SaveDataValidator validator;

    private void Awake()
    {
        //ISaveSerializer serializer = new JsonSaveSerializer();
        ISaveSerializer serializer = new BinarySaveSerializer();
        
        string filePath = Path.Combine(Application.persistentDataPath, SaveFileName + serializer.FileExtension);
        
        validator = new SaveDataValidator(unitCatalog);
        storage = new SaveFileStorage(serializer, filePath);
        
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
        if (!storage.Exists())
        {
            GameLogEvents.RaiseMessageLogged("No game loaded.");
            return;
        }

        try
        {
            GameSaveData saveData = storage.Load();
            validator.Validate(saveData);

            RestoreScene(saveData);
            
            GameLogEvents.RaiseMessageLogged("Game loaded.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            GameLogEvents.RaiseMessageLogged("Failed to load game.");
        }
    }

    private void RestoreScene(GameSaveData saveData)
    {
        matchManager.SuspendUpdates();
        
        try
        {
            ClearUnits();
            RestoreUnits(saveData.units);
            RestoreDestructibles(saveData.destructibles);
        }
        finally
        {
            matchManager.ResumeAndReevaluate();
        }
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
            FindObjectsInactive.Include);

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
    
    private void ClearUnits()
    {
        selectionManager.ClearSelection();
        
        var units = FindObjectsByType<Unit>(FindObjectsInactive.Include);

        foreach (var unit in units)
        {
            unitRegistry.Unregister(unit);
            unit.gameObject.SetActive(false);
            Destroy(unit.gameObject);
        }
    }

    private void RestoreUnits(List<UnitSaveData> units)
    {
        foreach (var data in units)
        {
            Unit prefab = unitCatalog.GetPrefab(data.unitTypeId);
            Transform parent = data.team == Team.Player ? playerTeamRoot : enemyTeamRoot;
            
            Unit unit = Instantiate(prefab, data.position, data.rotation, parent);
            
            unit.Initialize(data.team, data.control);
            unit.Health.RestoreHealth(data.currentHealth);
            
            unitRegistry.Register(unit);
        }
    }

    private void RestoreDestructibles(List<DestructibleSaveData> destructiblesData)
    {
        Dictionary<string, DestructibleSaveData> savedStates = new();

        foreach (var data in destructiblesData)
            savedStates.Add(data.id, data);
        
        var destructables = FindObjectsByType<SaveableDestructible>(FindObjectsInactive.Include);

        foreach (var destructable in destructables)
        {
            if (savedStates.TryGetValue(destructable.Id, out var state))
            {
                destructable.RestoreState(state.currentHealth, state.isDestroyed);
                
                savedStates.Remove(destructable.Id);
            }
            else
            {
                destructable.ResetState();
            }
        }
        
        foreach (var id in savedStates.Keys)
            Debug.LogWarning($"Destructible not found in scene: {id}");
    }
}