using UnityEngine;

namespace KDH.Scripts.Rooms.Notebook
{
    public class NotebookEventRoom : MonoBehaviour
    {
        [SerializeField] private Transform forbiddenFruitWeirdEventTrm;
        public static Transform forbiddenFruitTrm;

        private void Start()
        {
            forbiddenFruitTrm = forbiddenFruitWeirdEventTrm;
        }
    }
}
