using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.Players
{
    public class PlayerDeadSign : MonoBehaviour
    {
        [SerializeField] private Sprite img;
        [SerializeField] private Image targetImg;

        public void Show()
        {
            targetImg.gameObject.SetActive(true);
            targetImg.sprite = img;
        }
    }
}
