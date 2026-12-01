using KDH.Scripts.Rooms;
using KDH.Scripts.Rooms.Bed;
using KDH.Scripts.Rooms.Notebook;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class Nothing_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private Sprite curtainWeirdImg, notebookWeirdImg, bedRoomWeirdImg;
        [SerializeField] private Sprite curtainDefaultImg, notebookDefaultImg, bedRoomDefaultImg;

        public override void OnStartEvent()
        {
            NotebookEventRoom.SpriteRenderer.sprite = notebookWeirdImg;
            CurtainRoom.BackgroundSpriteRenderer.sprite = curtainWeirdImg;
            BedRoom.BackgroundSpriteRenderer.sprite = bedRoomWeirdImg;
        }

        public override void OnEndEvent()
        {
            NotebookEventRoom.SpriteRenderer.sprite = notebookDefaultImg;
            CurtainRoom.BackgroundSpriteRenderer.sprite = curtainDefaultImg;
            BedRoom.BackgroundSpriteRenderer.sprite = bedRoomDefaultImg;
        }
    }
}
