using KDH.Scripts.CoreLibs;
using KDH.Scripts.Rooms;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Heosu_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private FeedbackPlayer feedback;
        [SerializeField] private Sprite weirdEventSprite;
        [SerializeField] private GameObject shadowPrefab;

        private GameObject _shadowObj;
        private Sprite _defaultSprite;

        public override void OnStartEvent()
        {
            _defaultSprite = DoorRoom.SpriteRenderer.sprite;
            DoorRoom.SpriteRenderer.sprite = weirdEventSprite;
            _shadowObj = Instantiate(shadowPrefab, DoorRoom.WeirdObjSpawnTrm);
            Subscribe();
        }

        public override void OnEndEvent()
        {
            DoorRoom.SpriteRenderer.sprite = _defaultSprite;
            Destroy(_shadowObj);
        }

        private void Subscribe()
        {
            GameManager.Instance.DeathSequence.OnPlayScene.AddListener(
            feedback.PlayAllFeedback);
        }
    }
}
