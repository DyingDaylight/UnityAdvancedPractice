using System;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public void Save()
    {
        Debug.Log("Save requested");
        GameLogEvents.RaiseMessageLogged("Game saved.");
    }

    public void Load()
    {
        Debug.Log("Load requested");
        GameLogEvents.RaiseMessageLogged("Game loaded.");
    }   
}