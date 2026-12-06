using KDH.Scripts.Items;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts
{
    public class ResourceManager : MonoBehaviour, ISaveable
    {
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private ItemDatabaseSO itemDatabase;

        [SerializeField] private int _credit;

        public int Credit
        {
            get => _credit;
            set
            {
                _credit = Mathf.Max(0, value);
                OnCreditChange?.Invoke(Credit);
            }
        }

        private int _life;

        public int Life
        {
            get => _life;
            set
            {
                _life = Mathf.Max(0, value);
                OnChangeLife?.Invoke(Life);
            }
        }

        public event Action<int> OnCreditChange;
        public event Action OnItemBuy;
        public event Action<int> OnChangeLife;
        public event Action OnItemAmountChanged;

        private readonly Dictionary<ItemDataSO, int> _itemDict = new();
        private readonly Dictionary<ItemDataSO, int> _mailItemDict = new();
        private readonly Dictionary<ItemDataSO, int> _deliveryItemDict = new();
        public IReadOnlyDictionary<ItemDataSO, int> ItemDict => _itemDict;
        public IReadOnlyDictionary<ItemDataSO, int> MailItemDict => _mailItemDict;
        public IReadOnlyDictionary<ItemDataSO, int> DeliveryItemDict => _deliveryItemDict;

        private void Awake()
        {
            OnCreditChange += _uiManager.CreditText.SetCreditText;
            OnChangeLife += _uiManager.HealthText.ChangeHealthText;
            OnItemAmountChanged += _uiManager.InventoryUI.SetInventory;
        }

        private void Start()
        {
            DataManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            OnCreditChange -= _uiManager.CreditText.SetCreditText;
            OnChangeLife -= _uiManager.HealthText.ChangeHealthText;
            OnItemAmountChanged -= _uiManager.InventoryUI.SetInventory;

            DataManager.Instance.Unregister(this);
        }

        private static void AddCount(Dictionary<ItemDataSO, int> dict, ItemDataSO item, int count)
        {
            dict[item] = dict.TryGetValue(item, out int cur) ? cur + count : count;
        }

        public void AddDeliveryItem(ItemDataSO item, int count) // 주문
        {
            AddCount(_deliveryItemDict, item, count);
        }

        public void AddMailItem(ItemDataSO item, int count) // 우편함에 아이템 넣기
        {
            AddCount(_mailItemDict, item, count);
        }

        public void GetItem(ItemDataSO item, int count) // 즉시 아이템을 획득
        {
            AddCount(_itemDict, item, count);
            OnItemAmountChanged?.Invoke();
        }

        public void UseItem(CharacterStats target, ItemDataSO item, int count)
        {
            if (!GameManager.Instance.UIManager.InventoryUI.ExceptionMessage()) return;

            _itemDict[item] -= count;
            DHM.CharacterManager.Instance.UseItemOnCharacter(item, target);

            if (_itemDict[item] <= 0)
            {
                GameManager.Instance.UIManager.InventoryUI.RemoveCurrentItem();
                _itemDict.Remove(item);
            }

            if (item.itemType == ItemType.Food)
                GameManager.Instance.AudioPlayer.PlaySFX(Sound.Eat);
            else if (item.itemType == ItemType.Drink)
                GameManager.Instance.AudioPlayer.PlaySFX(Sound.Drink);

            OnItemAmountChanged?.Invoke();
        }

        public void GetCredit(int amount)
        {
            Credit += amount;
        }

        public void GetLife(int amount)
        {
            Life += amount;
        }

        public void UseCredit(int amount)
        {
            if (Credit < amount)
            {
                _uiManager.MessageUI.SetUI("크레딧이 부족합니다.");
                return;
            }

            Credit -= amount;
            OnItemBuy?.Invoke();
        }

        public void SubstractLife(int amount)
        {
            Life -= amount;
        }

        public void ClearDeliveryDict()
        {
            _deliveryItemDict.Clear();
        }

        public void ClearMailDict()
        {
            _mailItemDict.Clear();
        }

        public void InitMailBoxUI() // UnityEvent 연결됨
        {
            GameManager.Instance.MailObj.InitItem(MailItemDict);
        }

        // 자고 일어날 때만 호출할 것
        public void SaveData(SaveFile itemData)
        {
            itemData.itemData.ItemDict = ToIdDict(_itemDict);
            itemData.itemData.MailItemDict = ToIdDict(_mailItemDict);
            itemData.itemData.DeliveryItemDict = ToIdDict(_deliveryItemDict);
            itemData.itemData.credit = Credit;
            itemData.itemData.life = Life;
        }

        private static Dictionary<int, int> ToIdDict(Dictionary<ItemDataSO, int> source)
        {
            Dictionary<int, int> result = new Dictionary<int, int>();

            foreach (var pair in source)
            {
                result[pair.Key.itemID] = pair.Value;
            }

            return result;
        }

        public void LoadData(SaveFile itemData)
        {
            _itemDict.Clear();
            _mailItemDict.Clear();
            _deliveryItemDict.Clear();

            LoadDict(itemData.itemData.ItemDict, _itemDict);
            LoadDict(itemData.itemData.MailItemDict, _mailItemDict);
            LoadDict(itemData.itemData.DeliveryItemDict, _deliveryItemDict);

            Credit = itemData.itemData.credit;
            Life = itemData.itemData.life;

            OnItemAmountChanged?.Invoke();
        }

        private void LoadDict(Dictionary<int, int> source, Dictionary<ItemDataSO, int> target)
        {
            foreach (var value in source)
            {
                ItemDataSO item = itemDatabase.GetItem(value.Key);

                if (item == null)
                {
#if UNITY_EDITOR
                    Debug.Log($"{value.Key} 아이템을 찾을 수 없어요");
#endif
                    continue;
                }

                target[item] = value.Value;
            }
        }
    }
}