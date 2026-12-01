using UnityEngine;

namespace KDH.Scripts.Rooms.Notebook
{
    public class NotebookEventRoom : MonoBehaviour
    {
        [SerializeField] private Transform forbiddenFruitWeirdEventTrm;
        [SerializeField] private SpriteRenderer spriteRenderer;
        public static Transform forbiddenFruitTrm;
        public static SpriteRenderer SpriteRenderer;

        private void Start()
        {
            forbiddenFruitTrm = forbiddenFruitWeirdEventTrm;
            spriteRenderer = SpriteRenderer;
        }
    }
}
