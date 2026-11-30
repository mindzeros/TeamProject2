using UnityEngine;

namespace KDH.Scripts.Rooms
{
    public class DoorRoom : Room
    {
        [SerializeField] private Transform sumGaangeTrm;
        [SerializeField] private SpriteRenderer spriteRenderer;
        public static Transform SumGaangeTrm { get; private set; }
        public static SpriteRenderer SpriteRenderer { get; private set; }

        private void Start()
        {
            SumGaangeTrm = sumGaangeTrm;
            SpriteRenderer = spriteRenderer;
        }
    }
}
