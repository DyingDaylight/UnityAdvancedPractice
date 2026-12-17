using System;
using System.IO;

public class SaveFileStorage
{
    private readonly ISaveSerializer serializer;
    private readonly string filePath;

    public SaveFileStorage(ISaveSerializer serializer, string filePath)
    {
        this.serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        this.filePath = filePath;
    }

    public void Save(GameSaveData saveData)
    {
        byte[] data = serializer.Serialize(saveData);
        File.WriteAllBytes(filePath, data);
    }

    public GameSaveData Load()
    {
        byte[] bytes = File.ReadAllBytes(filePath);
        return serializer.Deserialize(bytes);
    }

    public bool Exists()
    {
        return File.Exists(filePath);
    }
}