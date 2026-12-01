using KDH.Scripts.Rooms.Notebook;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class ForbiddenFruit_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private GameObject weirdEventPrefab;

        private GameObject weirdEventObject;
        
        public override void OnStartEvent()
        {
            weirdEventObject = Instantiate(weirdEventPrefab, NotebookEventRoom.forbiddenFruitTrm);
        }

        public override void OnEndEvent()
        {
            Destroy(weirdEventObject);
        }
    }
}
