using UnityEngine;

namespace KDH.Scripts.Rooms
{
    public class DoorRoom : Room
    {
        [SerializeField] private Transform weirdObjSpawnTrm;
        [SerializeField] private SpriteRenderer spriteRenderer;
        public static Transform WeirdObjSpawnTrm { get; private set; }
        public static SpriteRenderer SpriteRenderer { get; private set; }

        private void Start()
        {
            WeirdObjSpawnTrm = weirdObjSpawnTrm;
            SpriteRenderer = spriteRenderer;
        }
    }
}
