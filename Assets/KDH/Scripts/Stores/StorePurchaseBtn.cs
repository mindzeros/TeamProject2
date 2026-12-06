using KDH.Scripts.Items;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KDH.Scripts.Stores
{
    public class StorePurchaseBtn : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private ItemSOHandler itemHandler;

        public void OnPointerEnter(PointerEventData eventData)
        {
            GameManager.Instance.StoreUI.SetitemInfo(itemHandler.ItemData);
        }
    }
}
