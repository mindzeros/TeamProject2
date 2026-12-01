using System.IO;
using UnityEngine;

namespace KDH.Scripts.Systems.Data
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance;

        private PlayerData _playerData = new PlayerData();
        private string _path;
        private string _fileName = "save";
    
        private void Awake()
        {
            #region Singleton
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(Instance.gameObject);
            }

            DontDestroyOnLoad(gameObject);
            #endregion

            _path = Application.persistentDataPath + "/";
        }

        public void LoadData()
        {
            string data = JsonUtility.ToJson(_playerData);
            _playerData = JsonUtility.FromJson<PlayerData>(data);
        }

        public void SaveData()
        {
            string data = JsonUtility.ToJson(_playerData);

            File.WriteAllText(_path + _fileName, data);
        }
    }
}

