using Newtonsoft.Json;
using System.IO;
using UnityEngine;

namespace KDH.Scripts.Systems.Data
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance;

        private PlayerData _playerData = new PlayerData();
        public PlayerData PlayerData => _playerData;
        private string _path;
        private string _fileName = "save";
    
        private void Awake()
        {
            #region Singleton
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            #endregion

            _path = Path.Combine(Application.persistentDataPath, _fileName);
        }

        private void Start()
        {
            LoadData();
        }

        private void LoadData() // 나중에 세이브 버전 여러개 만들면 다른 곳에서 호출하게 열어놔도 ㄱㅊ
        {
            if (!File.Exists(_path))
            {
                ResetData();
                return;
            }

            string data = File.ReadAllText(_path);
            _playerData = JsonConvert.DeserializeObject<PlayerData>(data) ?? new PlayerData(); // null이면 생성하기

#if UNITY_EDITOR
            Debug.Log("Load data");
#endif
        }

        public void SaveData()
        {
            string data = JsonConvert.SerializeObject(_playerData, Formatting.Indented); // Formatting.Indented는 "\n"을 써서 보기 좋게 저장됨, 배포할 떈 None으로 파일 용량 줄이기
            File.WriteAllText(_path, data);

#if UNITY_EDITOR
            Debug.Log("Save data");
#endif
        }

        public void ResetData()
        {
            _playerData = new PlayerData();
            SaveData();

#if UNITY_EDITOR
            Debug.Log("Initalize data");
#endif
        }
    }
}

