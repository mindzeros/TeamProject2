using System.Collections.Generic;
using KDH.Scripts.Items;
using UnityEngine;

namespace KDH.Scripts.Stores
{
    public class Store : MonoBehaviour
    {
        [Header("데이터")]
        [SerializeField] private List<ItemDataSO> _data;
        public HashSet<ItemDataSO> ItemDataSet { get; private set; }
        [field: SerializeField] public List<StoreItem> StoreItems = new();

        [SerializeField] private ItemSOHandler[] _itemSoHandlers;

        private List<ItemDataSO> _currentList;

        private void Awake()
        {
            AddSet();
            ResetItems();
        }
        
        private void AddSet()
        {
            ItemDataSet = new HashSet<ItemDataSO>(_data);
        }
        
        public void ResetItems()
        {
            _currentList = new List<ItemDataSO>(ItemDataSet);

            List<ItemDataSO> item = new();

            for (int i = 0; i < _currentList.Count; i++)
            {
                int a = Random.Range(0, _currentList.Count);

                if (item.Contains(_currentList[a]))
                {
                    i--;
                    continue;
                }

                item.Add(_currentList[a]);
            }

            int j = 0;
            
            foreach (var itemHandler in _itemSoHandlers)
            {
                itemHandler.SetItemData(item[j]);
                j++;
            }
        }
    }
}