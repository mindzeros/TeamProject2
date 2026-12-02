using UnityEngine;

namespace KDH.Scripts.Rooms.Bed
{
    public class BedRoom : Room
    {
        [SerializeField] private SpriteRenderer tagetSpriteRenderer;
        [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
        [SerializeField] private SpriteRenderer backgroundSleepingRenderer;
        public static SpriteRenderer SisterSpriteRenderer;
        public static SpriteRenderer BackgroundSpriteRenderer;
        public static SpriteRenderer BackgroundSleepingRenderer;

        private void Start()
        {
            SisterSpriteRenderer = tagetSpriteRenderer;
            BackgroundSpriteRenderer = backgroundSpriteRenderer;
            BackgroundSleepingRenderer = backgroundSleepingRenderer;
        }
    }
}
