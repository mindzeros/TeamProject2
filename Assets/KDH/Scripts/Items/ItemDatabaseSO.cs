using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Items
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "SO/KDH/ItemDataBase")]
    public class ItemDatabaseSO : ScriptableObject
    {
        [SerializeField] private List<ItemDataSO> items = new List<ItemDataSO>();

        private Dictionary<int, ItemDataSO> itemDict = new Dictionary<int, ItemDataSO>();

        private void OnEnable()
        {
            itemDict = null;
        }

        public ItemDataSO GetItem(int id)
        {
            if (itemDict == null)
            {
                itemDict = new Dictionary<int, ItemDataSO>();
                foreach (var item in items)
                {
                    if (item == null) continue;
                    itemDict[item.itemID] = item;
                }
            }

            return itemDict.TryGetValue(id, out var result) ? result : null;
        }
    }
}

