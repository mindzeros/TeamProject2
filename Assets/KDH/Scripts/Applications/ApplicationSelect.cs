using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KDH.Scripts.Applications
{
    public class ApplicationSelect : MonoBehaviour
    {
        [SerializeField] protected Color selectedColor;

        private List<AppBtn> buttons = new List<AppBtn>();

        public static AppBtn currentBtn;

        protected virtual void Start()
        {
            buttons = GetComponentsInChildren<AppBtn>().ToList();

            foreach (var btn in buttons)
            {
                btn.Btn.onClick.AddListener(SelectUI);
            }
        }

        public virtual void SelectUI()
        {
            foreach (var btn in buttons)
            {
                if (btn == currentBtn)
                {
                    btn.CoverUI.color = selectedColor;
                    continue;
                }

                btn.CoverUI.color = new Color(0, 0, 0, 0);
            }
        }
    }
}
