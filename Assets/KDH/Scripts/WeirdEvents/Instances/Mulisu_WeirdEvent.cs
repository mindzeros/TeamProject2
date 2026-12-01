using KDH.Scripts.Rooms;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Mulisu_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private Sprite picture;
        private Sprite defaultPicture;

        public override void OnStartEvent()
        {
            defaultPicture = DoorRoom.SpriteRenderer.sprite;
            DoorRoom.SpriteRenderer.sprite = picture;
        }

        public override void OnEndEvent()
        {
            DoorRoom.SpriteRenderer.sprite = defaultPicture;
        }
    }
}
