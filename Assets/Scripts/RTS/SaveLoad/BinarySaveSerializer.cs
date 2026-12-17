using System.IO;
using RTS.Units;
using UnityEngine;

public class BinarySaveSerializer : ISaveSerializer
{
    public string FileExtension => ".bin";

    public byte[] Serialize(GameSaveData saveData)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        
        writer.Write(saveData.version);
        
        writer.Write(saveData.units.Count);

        foreach (var unit in saveData.units)
        {
            writer.Write(unit.unitTypeId);
            writer.Write((int) unit.team);
            writer.Write((int) unit.control);
            
            writer.Write(unit.position.x);
            writer.Write(unit.position.y);
            writer.Write(unit.position.z);
            
            writer.Write(unit.rotation.x);
            writer.Write(unit.rotation.y);
            writer.Write(unit.rotation.z);
            writer.Write(unit.rotation.w);
            
            writer.Write(unit.currentHealth);
        }
        
        writer.Write(saveData.destructibles.Count);

        foreach (var destructible in saveData.destructibles)
        {
            writer.Write(destructible.id);
            writer.Write(destructible.currentHealth);
            writer.Write(destructible.isDestroyed);
        }
        
        writer.Flush();
        
        return stream.ToArray();
    }

    public GameSaveData Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        
        var result = new GameSaveData
        {
            version = reader.ReadInt32()
        };
        
        if (result.version != GameSaveData.CurrentVersion)
            throw new InvalidDataException($"Unsupported save version: {result.version}");
        
        int unitCount = reader.ReadInt32();
        
        if (unitCount < 0)
            throw new InvalidDataException("Invalid unit count.");
        
        for (int i = 0; i < unitCount; i++)
        {
            result.units.Add(new UnitSaveData
            {
                unitTypeId = reader.ReadString(),
                team = (Team)reader.ReadInt32(),
                control = (UnitControl)reader.ReadInt32(),

                position = new Vector3(
                    reader.ReadSingle(),
                    reader.ReadSingle(),
                    reader.ReadSingle()
                ),

                rotation = new Quaternion(
                    reader.ReadSingle(),
                    reader.ReadSingle(),
                    reader.ReadSingle(),
                    reader.ReadSingle()
                ),

                currentHealth = reader.ReadInt32()
            });
        }
        
        int destructibleCount = reader.ReadInt32();
        
        if (destructibleCount < 0)
            throw new InvalidDataException("Invalid destructible count.");
        
        for (int i = 0; i < destructibleCount; i++)
        {
            result.destructibles.Add(new DestructibleSaveData
            {
                id = reader.ReadString(),
                currentHealth = reader.ReadInt32(),
                isDestroyed = reader.ReadBoolean()
            });
        }
        
        if (stream.Position != stream.Length)
            throw new InvalidDataException("Unexpected trailing data.");
        
        return result;
    }
}