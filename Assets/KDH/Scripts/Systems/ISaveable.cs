namespace KDH.Scripts.Systems
{
    public interface ISaveable
    {
        void SaveData(SaveFile saveFile);
        void LoadData(SaveFile saveFile);
    }
}
