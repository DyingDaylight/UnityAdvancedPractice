using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public const int CurrentVersion = 1;
    
    public int version = 1;
    public List<UnitSaveData> units = new();
    public List<DestructibleSaveData> destructibles = new();
}