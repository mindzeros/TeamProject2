using Assets.KDH.Scripts.UIs;
using KDH.Scripts.Items;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.UIs
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private ResourceManager resources;
        [field: SerializeField] public Button InventoryOnBtn { get; private set; } 
        [SerializeField] private InvetoryItemListUI[] listUIs;
        [SerializeField] private SelectCurrentItem selectCurrentItem;
        [SerializeField] private Button useBtn;

        [Header("Current Item Info UI")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI itemInfoDesc;
        [SerializeField] private Image icon;

        public static ItemDataSO CurrentItem { get; set; }
        public static Action OnCurrentItemChanged;
        public CharacterStats CurrentTarget { get; set; }

        private void Awake()
        {
            useBtn.onClick.AddListener(() =>
            {
                ExceptionMessage();
                SetInventory();
                GameManager.Instance.Resources.UseItem(CurrentTarget, CurrentItem, 1);
            });
        }

        public bool ExceptionMessage()
        {
            if (!selectCurrentItem.HasSelected())
            {
                GameManager.Instance.UIManager.MessageUI.SetUI("플레이어를 선택해 주세요");

                return false;
            }
            else if (CurrentItem == null)
            {
                GameManager.Instance.UIManager.MessageUI.SetUI("아이템을 선택해 주세요");

                return false;
            }

            return true;
        }

        private void Start()
        {
            OnCurrentItemChanged += ChangeCurrentItemInfo;
        }

        private void OnDestroy()
        {
            OnCurrentItemChanged -= ChangeCurrentItemInfo;
        }

        public void SetInventory()
        {
            foreach (var ui in listUIs)
            {
                ui.Generate(resources.ItemDict);
            }
        }

        public void RemoveCurrentItem()
        {
            CurrentItem = null;
            ResetCurrentItemInfo();
        }

        private void ResetCurrentItemInfo()
        {
            nameText.SetText("");
            descriptionText.SetText("");
            itemInfoDesc.SetText("");
            icon.sprite = null;
        }

        private void ChangeCurrentItemInfo()
        {
            nameText.SetText(CurrentItem.itemName);
            descriptionText.SetText(CurrentItem.itemDescription);
            itemInfoDesc.SetText("배고픔: " + CurrentItem.hunger + " 갈증: " + CurrentItem.thirst);
            icon.sprite = CurrentItem.itemIcon;
        }
    }
}
