using KDH.Scripts.Rooms;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Heosu_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private Sprite weirdEventSprite;
        private Sprite _defaultSprite;

        public override void OnStartEvent()
        {
            _defaultSprite = DoorRoom.SpriteRenderer.sprite;
            DoorRoom.SpriteRenderer.sprite = weirdEventSprite;
        }

        public override void OnEndEvent()
        {
            DoorRoom.SpriteRenderer.sprite = _defaultSprite;
        }
    }
}
