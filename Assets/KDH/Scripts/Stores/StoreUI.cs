using KDH.Scripts.Applications;
using KDH.Scripts.UIs;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDH.Scripts.Stores
{
    public class StoreUI : MonoBehaviour, IApplicable
    {
        [Header("Application Settings")]
        [field: SerializeField] public GameObject TargetApplication { get; set; }
        [field: SerializeField] public GameObject WorkApp { get; set; }
        [SerializeField] private ApplicationController _applicationController;
        [SerializeField] private PopUpUIMotion popUIMotionUIMotion;
        [SerializeField] private Button _backgroundBtn;
        [SerializeField] private Button _activeButton;
        [SerializeField] private Button _normalizeButton;
        [SerializeField] private Button _closeButton;
        public GameObject GameObject => gameObject;
        public event Action OnChangeActive;

        [Header("UI Settings")]
        [field: SerializeField] public Image showItemImage { get; private set; }
        [field: SerializeField] public TextMeshProUGUI itemNameText { get; private set; }
        [field: SerializeField] public TextMeshProUGUI itemDesc { get; private set; }
        [field: SerializeField] public TextMeshProUGUI itemInfo { get; private set; }

        void Start()
        {
            OnChangeActive += popUIMotionUIMotion.ActiveAnimation;

            TargetApplication.SetActive(true); // <= 이부분 초기화 시작하면 자동으로 끄고 시작할려고 추가한 부분
            OnChangeActive?.Invoke(); // <= 이부분 초기화 시작하면 자동으로 끄고 시작할려고 추가한 부분

            //_backgroundBtn.onClick.AddListener(ActiveTrue);
            //_backgroundBtn.onClick.AddListener(HandleChangeActive);
            _activeButton.onClick.AddListener(ActiveTrue);
            _activeButton.onClick.AddListener(HandleChangeActive);
            _normalizeButton.onClick.AddListener(() =>
            {
                GameManager.Instance.AudioPlayer.PlaySFX(Sound.MouseClick);
                popUIMotionUIMotion.NormalizeAnimation(); 
            });
            _closeButton.onClick.AddListener(ActiveFalse);
            _closeButton.onClick.AddListener(HandleChangeActive);

            GameManager.Instance.OnDayChanged += ResetItemInfo;
        }

        void OnDestroy()
        {
            OnChangeActive -= popUIMotionUIMotion.ActiveAnimation;

            _backgroundBtn.onClick.RemoveAllListeners();
            _activeButton.onClick.RemoveAllListeners();
            _closeButton.onClick.RemoveAllListeners();
            GameManager.Instance.OnDayChanged -= ResetItemInfo;
        }

        private void ActiveTrue() // 킬 때는 다 키는데 이미 어플이 켜져있으면 그냥 순서 바꾸기만
        {
            if (TargetApplication.activeSelf == true)
            {
                return;
            }

            WorkApp.SetActive(true);
            popUIMotionUIMotion.ActiveTrueAnimation();
        }

        private void ActiveFalse() // 프로그램을 끌 때 전부 종료
        {
            WorkApp.SetActive(false);
            popUIMotionUIMotion.ActiveFalseAnimation();
        }

        public void HandleChangeActive()
        {
            _applicationController.Init(this);

            GameManager.Instance.AudioPlayer.PlaySFX(Sound.MouseClick);
        }

        public void SetUnEnableWorkApp(bool isActive)
        {
            WorkApp.SetActive(isActive);
        }

        public void ResetItemInfo()
        {
            showItemImage.sprite = null;
            itemNameText.SetText("");
            itemDesc.SetText("");
            itemInfo.SetText("");
        }

        public void SetitemInfo(ItemDataSO item)
        {
            if (item == null)
            {
                showItemImage.sprite = null;
                itemNameText.SetText("");
                itemDesc.SetText("");
                itemInfo.SetText("");
                return;
            }

            showItemImage.sprite = item.itemIcon;
            itemNameText.SetText(item.itemName);
            itemDesc.SetText(item.itemDescription);
            itemInfo.SetText("배고픔: " + item.hunger + "\n" + "목마름: " + item.thirst);
        }
    }
}
