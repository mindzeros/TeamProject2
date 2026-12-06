using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDH.Scripts.Systems.Data
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance;

        public PlayerData PlayerData => _file.playerData;
        public GameData GameData => _file.gameData;
        public ItemData ItemData => _file.itemData;
        public WeirdEventData WeirdEventData => _file.weirdEventData;

        public bool BlockSave { get; private set; }

        private SaveFile _file = new SaveFile();
        private readonly List<ISaveable> _saveables = new();
        private string _path;

        private void Awake()
        {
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

            _path = Path.Combine(Application.persistentDataPath, "save.json");
            ReadFile();

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            BlockSave = false;
            _saveables.RemoveAll(s => s == null || (s is UnityEngine.Object o && o == null));
        }

        private void ReadFile()
        {
            if (!File.Exists(_path))
            {
                _file = new SaveFile();
                return;
            }

            string json = File.ReadAllText(_path);
            _file = JsonConvert.DeserializeObject<SaveFile>(json) ?? new SaveFile();

#if UNITY_EDITOR
            Debug.Log("Load data");
#endif
        }

        private void WriteFile()
        {
            string json = JsonConvert.SerializeObject(_file, Formatting.Indented);
            File.WriteAllText(_path, json);
        }

        public void Register(ISaveable saveable)
        {
            if (_saveables.Contains(saveable)) return;

            _saveables.Add(saveable);
            saveable.LoadData(_file);
        }

        public void Unregister(ISaveable saveable) => _saveables.Remove(saveable);

        public void SaveAllData()
        {
            if (BlockSave)
            {
#if UNITY_EDITOR
                Debug.Log("저장 막힘 (사망 초기화 직후)");
#endif
                return;
            }

            foreach (var s in _saveables)
                s.SaveData(_file);

            WriteFile();

#if UNITY_EDITOR
            Debug.Log("Save data");
#endif
        }

        public void ResetData()
        {
            _file = new SaveFile();
            WriteFile();
            BlockSave = true;

#if UNITY_EDITOR
            Debug.Log("Initialize data");
#endif
        }
    }
}