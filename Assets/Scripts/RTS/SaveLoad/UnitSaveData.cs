using System;
using RTS.Units;
using UnityEngine;

[Serializable]
public class UnitSaveData
{
    public string unitTypeId;
    public Team team;
    public UnitControl control;
    public Vector3 position;
    public Quaternion rotation;
    public int currentHealth;
}