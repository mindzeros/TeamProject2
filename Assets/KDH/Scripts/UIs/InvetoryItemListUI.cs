using System.Collections.Generic;
using UnityEngine;

namespace Assets.KDH.Scripts.UIs
{
    internal class InvetoryItemListUI : MonoBehaviour
    {
        [SerializeField] private ItemType type;
        [SerializeField] private Transform spawnTrm;
        [SerializeField] private InventoryItemSourceUI itemSourceUIPrefab;

        public void Generate(IReadOnlyDictionary<ItemDataSO, int> dict)
        {
            Remove();

            foreach (var item in dict)
            {
                if (item.Key.itemType == type)
                {

                    var ui = Instantiate(itemSourceUIPrefab, spawnTrm);
                    ui.CountText.SetText("x" + item.Value);
                    ui.Icon.sprite = item.Key.itemIcon;
                    ui.ItemData = item.Key;
                }
            }
        }

        private void Remove()
        {
            for (int i = 0; i < spawnTrm.childCount; i++)
            {
                Destroy(spawnTrm.GetChild(i).gameObject);
            }
        }
    }
}
