using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    public class WeirdEventManager : MonoBehaviour, ISaveable
    {
        public AbstractWeirdEvent AbstractWeirdEvent { get; private set; }

        [field: SerializeField] public Transform WeirdEventSpawner { get; private set; }

        public bool HasWeirdEvent { get; set; }

        private bool _savedHasEvent; // 불러온 저장값

        private void Start()
        {
            DataManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            if (DataManager.Instance != null)
                DataManager.Instance.Unregister(this);
        }

        private void StartEvents()
        {
            if (AbstractWeirdEvent == null) return;

            AbstractWeirdEvent.OnStartEvent();
        }

        public void EndEvents()
        {
            if (AbstractWeirdEvent == null) return;

            var currentWeirdEvent = AbstractWeirdEvent;
            AbstractWeirdEvent = null;

            currentWeirdEvent.OnEndEvent();
            Destroy(currentWeirdEvent.gameObject);
        }

        public void ReplaceAndStartEvent(GameObject prefab)
        {
            EndEvents();

            if (prefab == null)
            {
                AbstractWeirdEvent = null;
                return;
            }

            GameObject instance = Instantiate(prefab, WeirdEventSpawner);
            AbstractWeirdEvent = instance.GetComponent<AbstractWeirdEvent>();

            StartEvents();
        }
        public void RestoreEvent()
        {
            bool has = DataManager.Instance.WeirdEventData.HasWeirdEvent;
            var gm = GameManager.Instance;

            GameObject prefab = (has && gm.CurrentDay < gm.DailySurveyList.Length)
                ? gm.DailySurveyList[gm.CurrentDay].weridEvent
                : null;

            HasWeirdEvent = has && prefab != null;
            if (HasWeirdEvent)
                ReplaceAndStartEvent(prefab);
        }

        public void SaveData(SaveFile file) => file.weirdEventData.HasWeirdEvent = HasWeirdEvent;

        public void LoadData(SaveFile file)
        {
            _savedHasEvent = file.weirdEventData.HasWeirdEvent;
            HasWeirdEvent = _savedHasEvent;
        }
    }
}