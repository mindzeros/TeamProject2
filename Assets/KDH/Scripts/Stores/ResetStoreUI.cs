using UnityEngine;

namespace KDH.Scripts.Stores
{
    public class ResetStoreUI : MonoBehaviour
    {
        [SerializeField] private StoreUI ui;

        private void OnEnable()
        {
            ui.ResetItemInfo();
        }
    }
}
