using System.Text;
using UnityEngine;

public class JsonSaveSerializer : ISaveSerializer
{
    public string FileExtension => ".json";
    
    public byte[] Serialize(GameSaveData saveData)
    {
        string json = JsonUtility.ToJson(saveData, true);
        return Encoding.UTF8.GetBytes(json);
    }

    public GameSaveData Deserialize(byte[] data)
    {
        string json = Encoding.UTF8.GetString(data);
        return JsonUtility.FromJson<GameSaveData>(json);
    }
}