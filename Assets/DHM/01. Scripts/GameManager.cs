using KDH.Scripts.Players;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DHM
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("생존자 정보")]
        [field: SerializeField] public CharacterStats Player { get; private set; }
        [field: SerializeField] public CharacterStats Sister { get; private set; }

        [Header("플레이어 UI")]
        [SerializeField] private PlayerDeadSign deadPlayerSignUI;
        [SerializeField] private SelectPlayer playerSelectUI;
        public TextMeshProUGUI playerHungerText;
        public TextMeshProUGUI playerThirstText;

        [Header("여동생 UI")]
        [SerializeField] private PlayerDeadSign deadSisterSignUI;
        [SerializeField] private SelectPlayer sisterSelectUI;
        public TextMeshProUGUI sisterHungerText;
        public TextMeshProUGUI sisterThirstText;

        private Dictionary<string, int> itemUseCounts = new Dictionary<string, int>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            Player.Init();
            Sister.Init();

            UpdateAllUI();

            Player.OnDead += deadPlayerSignUI.Show;
            Player.OnDead += () => playerSelectUI.playerIconBtns.enabled = false;
            Sister.OnDead += deadSisterSignUI.Show;
            Sister.OnDead += () => sisterSelectUI.playerIconBtns.enabled = false;
        }

        private void OnDestroy()
        {
            Player.OnDead -= deadPlayerSignUI.Show;
            Player.OnDead -= () => playerSelectUI.playerIconBtns.enabled = false;
            Sister.OnDead -= deadSisterSignUI.Show;
            Sister.OnDead -= () => sisterSelectUI.playerIconBtns.enabled = false;
        }

        public void OnClickNextDayButton()
        {
            Sister.PassDay();
            Sister.SetDead();
            CheckDeath(Sister);
            
            Player.PassDay();
            Player.SetDead();
            CheckDeath(Player);

            UpdateAllUI();
        }

        public void UseItemOnCharacter(ItemDataSO item, CharacterStats target)
        {
            if (item == null || target == null) return;

            item.Use(target);

            HandleSpecialEffect(item);

            UpdateAllUI();
        }

        private void HandleSpecialEffect(ItemDataSO item)
        {
            //switch (item.specialEvent)
            //{
            //    case ItemSpecialEvent.HiddenEndingTrigger:
            //        if (!itemUseCounts.ContainsKey(item.itemID))
            //        {
            //            itemUseCounts[item.itemID] = 0;
            //        }

            //        itemUseCounts[item.itemID]++;
            //        Debug.Log($"{item.itemName} 누적 횟수: {itemUseCounts[item.itemID]}회");

            //        if (itemUseCounts[item.itemID] >= hiddenEndingThreshold)
            //        {
            //            TriggerHiddenEnding(item);
            //        }
            //        break;

            //    case ItemSpecialEvent.NegativeEvent:
            //        Debug.LogWarning($"{item.itemName} 아이템 복용. 부정적 이벤트 발생.");
            //        break;

            //    case ItemSpecialEvent.None:
            //    default:
            //        break;
            //}
        }

        private void TriggerHiddenEnding(ItemDataSO item)
        {
            Debug.LogError($"{item.itemName} 아이템을 충분히 섭취하여 히든 엔딩으로 진입");
        }

        private void UpdateAllUI()
        {
            if (playerHungerText != null) playerHungerText.text = $"{Player.currentHunger} / {Player.maxHunger}";
            if (playerThirstText != null) playerThirstText.text = $"{Player.currentThirst} / {Player.maxThirst}";

            if (sisterHungerText != null) sisterHungerText.text = $"{Sister.currentHunger} / {Sister.maxHunger}";
            if (sisterThirstText != null) sisterThirstText.text = $"{Sister.currentThirst} / {Sister.maxThirst}";
        }

        private void CheckDeath(CharacterStats survivor)
        {
            if (survivor.currentHunger <= 0f && survivor.currentThirst <= 0f)
            {
                survivor.OnDead?.Invoke();
            }
        }
    }
}