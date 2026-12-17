using System;
using System.Collections.Generic;
using System.IO;
using RTS.Units;
using UnityEngine;

public class SaveDataValidator
{
    private readonly UnitCatalog unitCatalog;

    public SaveDataValidator(UnitCatalog unitCatalog)
    {
        this.unitCatalog = unitCatalog;
    }

    public void Validate(GameSaveData data)
    {
        if (data == null)
            throw new InvalidDataException("Save data is empty.");

        if (data.version != GameSaveData.CurrentVersion)
            throw new InvalidDataException($"Unsupported save version: {data.version}");

        if (data.units == null)
            throw new InvalidDataException("Unit data is missing.");

        if (data.destructibles == null)
            throw new InvalidDataException("Destructible data is missing.");

        foreach (var unitSaveData in data.units)
            ValidateUnit(unitSaveData);
        
        ValidateDestructibles(data.destructibles);
    }

    private void ValidateUnit(UnitSaveData data)
    {
        if (data == null)
            throw new InvalidDataException("Empty unit data.");

        if (string.IsNullOrEmpty(data.unitTypeId))
            throw new InvalidDataException("Missing unit type ID.");

        var prefab = unitCatalog.GetPrefab(data.unitTypeId);

        if (prefab == null)
            throw new InvalidDataException($"Unknown unit type: {data.unitTypeId}");

        if (!Enum.IsDefined(typeof(Team), data.team))
            throw new InvalidDataException("Invalid unit team.");

        if (!Enum.IsDefined(typeof(UnitControl), data.control))
            throw new InvalidDataException("Invalid unit control.");

        if (data.currentHealth <= 0 || data.currentHealth > prefab.Config.MaxHealth)
            throw new InvalidDataException($"Invalid health for unit: {data.unitTypeId}");
        
        if (!IsFinite(data.position.x) || !IsFinite(data.position.y) || !IsFinite(data.position.z))
            throw new InvalidDataException("Invalid unit position.");
        
        if (!IsFinite(data.rotation.x) || !IsFinite(data.rotation.y) || !IsFinite(data.rotation.z))
            throw new InvalidDataException("Invalid unit rotation.");
        
        if (Math.Abs(Quaternion.Dot(data.rotation, data.rotation) - 1f) > 0.001f)
            throw new InvalidDataException("Invalid quaternion magnitude.");
    }

    private void ValidateDestructibles(List<DestructibleSaveData> destructibles)
    {
        var ids = new HashSet<string>();

        foreach (var data in destructibles)
        {
            if (data == null)
                throw new InvalidDataException("Empty destructible data.");
            
            if (string.IsNullOrEmpty(data.id))
                throw new InvalidDataException("Missing destructible ID.");
            
            if (!ids.Add(data.id))
                throw new InvalidDataException($"Duplicate destructible ID: {data.id}");
            
            if (data.currentHealth < 0)
                throw new InvalidDataException($"Invalid destructible health: {data.id}");
            
            if (data.isDestroyed != (data.currentHealth == 0))
                throw new InvalidDataException($"Inconsistent destructible state: {data.id}");
        }
    }
    
    private bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

}