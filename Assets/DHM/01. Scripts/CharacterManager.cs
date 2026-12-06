using Cysharp.Threading.Tasks;
using KDH.Scripts;
using KDH.Scripts.Players;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using TMPro;
using UnityEngine;

namespace DHM
{
    public class CharacterManager : MonoBehaviour, ISaveable
    {
        public static CharacterManager Instance;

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

        private bool _isGameOver; // 게임오버 처리 중복 방지

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            Player.OnDead += deadPlayerSignUI.Show;
            Player.OnDead += DisablePlayerBtn;
            Sister.OnDead += deadSisterSignUI.Show;
            Sister.OnDead += DisableSisterBtn;

            DataManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            Player.OnDead -= deadPlayerSignUI.Show;
            Player.OnDead -= DisablePlayerBtn;
            Sister.OnDead -= deadSisterSignUI.Show;
            Sister.OnDead -= DisableSisterBtn;

            if (DataManager.Instance != null)
                DataManager.Instance.Unregister(this);
        }

        private void DisablePlayerBtn() => playerSelectUI.playerIconBtns.enabled = false;
        private void DisableSisterBtn() => sisterSelectUI.playerIconBtns.enabled = false;

        public void OnClickNextDayButton()
        {
            Sister.PassDay();
            Sister.SetDead(() => GameManager.Instance.SisterObj.SetActive(false));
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

            if (survivor != Player || _isGameOver) return; // 주인공만 게임오버 처리

            if (survivor.currentHunger <= 0f && survivor.currentThirst <= 0f)
            {
                GameOver("주인공이 굶주려서 사망");
                return;
            }

            if (GameManager.Instance.Resources.Life <= 0)
            {
                GameOver("체력을 모두 소진해서 사망");
            }
        }

        private void GameOver(string reason)
        {
            _isGameOver = true;
            DataManager.Instance.ResetData(); // 파일 초기화 + 이후 저장 차단
            SceneLoadManager.Instance.ChangeScene(2.0f, 1, 1, Color.black, "GameOver", reason).Forget();
        }

        private void ApplyDeadUI(CharacterStats stats, PlayerDeadSign sign, SelectPlayer select)
        {
            if (!stats.IsDead) return;

            sign.Show();
            select.playerIconBtns.enabled = false;
        }

        public void SaveData(SaveFile data)
        {
            data.playerData.player = Player.ToStatus();
            data.playerData.sister = Sister.ToStatus();
        }

        public void LoadData(SaveFile data)
        {
            Player.FromStatus(data.playerData.player);
            Sister.FromStatus(data.playerData.sister);

            ApplyDeadUI(Player, deadPlayerSignUI, playerSelectUI);
            ApplyDeadUI(Sister, deadSisterSignUI, sisterSelectUI);

            if (Sister.IsDead && GameManager.Instance.SisterObj != null)
                GameManager.Instance.SisterObj.SetActive(false);

            UpdateAllUI();
        }
    }
}