using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.Applications
{
    public class AppBtn : MonoBehaviour
    {
        [field: SerializeField] public Image CoverUI { get; private set; }
        public Button Btn { get; private set; }

        protected virtual void Awake()
        {
            Btn = GetComponentInChildren<Button>(true);
            Btn.onClick.AddListener(Select);
        }

        protected virtual void OnDestroy()
        {
            Btn.onClick.RemoveAllListeners();
        }

        protected virtual void Select()
        {
            ApplicationSelect.currentBtn = this;
        }
    }
}
