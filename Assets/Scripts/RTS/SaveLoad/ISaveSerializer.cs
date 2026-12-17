public interface ISaveSerializer
{
    byte[] Serialize(GameSaveData saveData);
    GameSaveData Deserialize(byte[] data);
}