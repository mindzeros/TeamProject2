using KDH.Scripts.Items;
using KDH.Scripts.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.Stores
{
    public class StoreItem : MonoBehaviour
    {
        [field: SerializeField] public Button purchaseBtn;

        private ResourceManager _resourceManager;
        
        private ItemSOHandler _itemhandler;
        
        void Awake()
        {
            _itemhandler = GetComponentInChildren<ItemSOHandler>();
            _resourceManager = FindFirstObjectByType<ResourceManager>();
            
            purchaseBtn.onClick.AddListener(() =>
            {
                Purchase();
            });
        }

        private void Purchase()
        {
            if (_resourceManager.Credit >= _itemhandler.ItemData.price)
            {
                _resourceManager.AddDeliveryItem(_itemhandler.ItemData, 1);
                _resourceManager.UseCredit(_itemhandler.ItemData.price);
            }
            else
            {
                GameManager.Instance.UIManager.MessageUI.SetUI("크레딧이 부족합니다");
            }
        }
    }
}
