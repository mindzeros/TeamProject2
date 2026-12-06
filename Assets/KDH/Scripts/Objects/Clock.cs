using TMPro;
using UnityEngine;

namespace KDH.Scripts.Object
{
    public class Clock : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private NotebookClock clock;

        private void Start()
        {
            clock.OnTimeChanged += () => text.SetText(clock.GetTime());
            clock.OnTimeChanged += () => text.SetText(clock.GetTime());
        }

        public void ActiveTrigger()
        {
            text.gameObject.SetActive(!text.gameObject.activeSelf);
        }
    }
}
