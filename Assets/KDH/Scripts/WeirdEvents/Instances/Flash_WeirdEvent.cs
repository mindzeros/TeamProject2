using KDH.Scripts.CoreLibs;
using KDH.Scripts.Rooms;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Flash_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private FeedbackPlayer _feedbackPlayer;

        [SerializeField] private GameObject sumGaangePrefab;

        private GameObject _sumGaangeObj;

        public override void OnStartEvent()
        {
            _sumGaangeObj = Instantiate(sumGaangePrefab, DoorRoom.WeirdObjSpawnTrm);
            Subscribe();
        }

        public override void OnEndEvent()
        {
            Destroy(_sumGaangeObj);
        }

        private void Subscribe()
        {
            GameManager.Instance.DeathSequence.OnPlayScene.AddListener(_feedbackPlayer.PlayAllFeedback);
        }
    }
}
