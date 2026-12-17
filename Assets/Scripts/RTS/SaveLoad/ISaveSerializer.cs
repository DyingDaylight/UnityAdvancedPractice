public interface ISaveSerializer
{
    string FileExtension { get; }
    
    byte[] Serialize(GameSaveData saveData);
    GameSaveData Deserialize(byte[] data);
}