using KDH.Scripts.Rooms.Bed;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class EdaeaWorld_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private Material glitchMaterial;
        [SerializeField] private Material defaultMaterial;

        public override void OnStartEvent()
        {
            BedRoom.SisterSpriteRenderer.material = glitchMaterial;
        }

        public override void OnEndEvent()
        {
            BedRoom.SisterSpriteRenderer.material = defaultMaterial;
        }
    }
}
