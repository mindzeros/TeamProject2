using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.Items
{
    public class ItemSOHandler : MonoBehaviour
    {
        public ItemDataSO ItemData { get; private set; }

        [SerializeField] private Image panel, purChaseBtn;
        [SerializeField] private TextMeshProUGUI _cost;
        [SerializeField] private Image _icon;
        
        public void SetItemData(ItemDataSO item)
        {
            ItemData = item;

            if (ItemData == null)
            {
                _cost.SetText("");
                _icon.sprite = null;
                
                return;
            }

            UpdateItemInfo(item);
            _icon.sprite = ItemData.itemIcon;
        }

        private void UpdateItemInfo(ItemDataSO item)
        {
            _cost.SetText($"{ItemData.price}크레딧");
        }
    }
}
