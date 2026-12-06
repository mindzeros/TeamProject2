using KDH.Scripts.Rooms.Bed;
using KDH.Scripts.Rooms.Notebook;
using UnityEngine;

namespace KDH.Scripts.Rooms
{
    public class RoomObjectsHandler : MonoBehaviour
    {
        [SerializeField] private Transform forbiddenFruitWeirdEventTrm;

        [SerializeField] private SpriteRenderer tagetSpriteRenderer;
        [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
        [SerializeField] private SpriteRenderer backgroundSleepingRenderer;

        [SerializeField] private Transform doorWeirdObjTrm;
        [SerializeField] private SpriteRenderer doorSpriteRenderer;

        private void Start()
        {
            NotebookEventRoom.forbiddenFruitTrm = forbiddenFruitWeirdEventTrm;

            BedRoom.SisterSpriteRenderer = tagetSpriteRenderer;
            BedRoom.BackgroundSpriteRenderer = backgroundSpriteRenderer;
            BedRoom.BackgroundSleepingRenderer = backgroundSleepingRenderer;

            DoorRoom.WeirdObjSpawnTrm = doorWeirdObjTrm;
            DoorRoom.SpriteRenderer = doorSpriteRenderer;
        }
    }
}
