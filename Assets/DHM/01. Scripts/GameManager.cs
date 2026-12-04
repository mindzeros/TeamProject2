using Cysharp.Threading.Tasks;
using KDH.Scripts.Players;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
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

            UpdateAllUI();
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

            if (survivor.characterName == "백우빈" && survivor.currentHunger <= 0f && survivor.currentThirst <= 0)
            {
                // TODO
                SceneLoadManager.Instance.ChangeScene(2.0f, 1, 1 , Color.black, "GameOver", "주인공이 굶주려서 사망").Forget();
                DataManager.Instance.SaveData();
                return;
            }

            if (survivor.characterName == "백우빈" && KDH.Scripts.GameManager.Instance.Resources.Life <= 0)
            {
                SceneLoadManager.Instance.ChangeScene(2.0f, 1, 1, Color.black, "GameOver", "체력을 모두 소진해서 사망").Forget();
                DataManager.Instance.SaveData();
                return;
            }
        }
    }
}