using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace KDH.Scripts.Systems.Data
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance;

        private SaveFile _file = new SaveFile();
        private readonly List<ISaveable> _saveables = new();
        private string _path;

        private void Awake()
        {
            if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
            else { Destroy(gameObject); return; }

            _path = Path.Combine(Application.persistentDataPath, "save.json");
            ReadFile();
        }

        private void ReadFile()
        {
            if (!File.Exists(_path)) { _file = new SaveFile(); return; }

            string json = File.ReadAllText(_path);
            _file = JsonConvert.DeserializeObject<SaveFile>(json) ?? new SaveFile();
        }

        // 매니저가 Start에서 호출: 등록과 동시에 복원
        public void Register(ISaveable saveable)
        {
            if (_saveables.Contains(saveable)) return;

            _saveables.Add(saveable);
            saveable.LoadData(_file);
        }

        public void Unregister(ISaveable saveable) => _saveables.Remove(saveable);

        // 자고 일어날 때만 호출
        public void SaveAllData()
        {
            foreach (var s in _saveables)
                s.SaveData(_file);

            File.WriteAllText(_path, JsonConvert.SerializeObject(_file, Formatting.Indented));
        }

        public void ResetData()
        {
            _file = new SaveFile();
            File.WriteAllText(_path, JsonConvert.SerializeObject(_file, Formatting.Indented));
        }
    }
}

