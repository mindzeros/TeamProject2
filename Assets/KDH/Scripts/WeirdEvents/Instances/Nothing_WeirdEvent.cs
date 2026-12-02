using KDH.Scripts.Rooms;
using KDH.Scripts.Rooms.Bed;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Nothing_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private Sprite bedRoomWeirdImg;
        [SerializeField] private Sprite bedRoomDefaultImg;
        [SerializeField] private Sprite bedRoomSleepingDefaultImg;

        public override void OnStartEvent()
        {
            CurtainRoom.S_Nothing = true;
            BedRoom.BackgroundSpriteRenderer.sprite = bedRoomWeirdImg;
            BedRoom.BackgroundSleepingRenderer.sprite = bedRoomWeirdImg;
        }

        public override void OnEndEvent()
        {
            BedRoom.BackgroundSpriteRenderer.sprite = bedRoomDefaultImg;
            BedRoom.BackgroundSleepingRenderer.sprite = bedRoomSleepingDefaultImg;
            CurtainRoom.S_Nothing = false;
            CurtainRoom.IsRunning = false;
        }
    }
}
