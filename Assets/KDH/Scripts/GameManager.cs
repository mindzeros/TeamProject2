using KDH.Scripts.Mails;
using KDH.Scripts.Rooms;
using KDH.Scripts.Sounds;
using KDH.Scripts.Stores;
using KDH.Scripts.Surveies;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using KDH.Scripts.WeirdEvents;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Yarn.Unity;

namespace KDH.Scripts
{
    public class GameManager : MonoBehaviour, ISaveable
    {
        private const int EndingDay = 15;

        public static GameManager Instance;

        [Header("Settings")]
        public SurveyQuizSO CurrentSurvey { get; set; }
        [field: SerializeField] public int CurrentDay { get; private set; }

        [Header("Data")]
        [field: SerializeField] public DailySurveyListSO[] DailySurveyList { get; private set; }
        public DailySurveyListSO TodaySurveies { get; set; }

        [Header("Modules")]
        [field: SerializeField] public DHM.CharacterManager DHM_gameManager { get; private set; }
        [field: SerializeField] public WeirdEventManager WeirdEventManager { get; private set; }
        [field: SerializeField] public ResourceManager Resources { get; private set; }
        [field: SerializeField] public UIManager UIManager { get; private set; }
        [field: SerializeField] public AudioController AudioPlayer { get; private set; }
        [field: SerializeField] public RoomViewController RoomViewController { get; private set; }
        [field: SerializeField] public Survey Survey { get; private set; }
        [field: SerializeField] public StoreUI StoreUI { get; private set; }
        [field: SerializeField] public Mail MailObj { get; private set; }
        [field: SerializeField] public DeathSequence DeathSequence { get; private set; }

        [SerializeField] private DialogueRunner dialogueRunner;
        [SerializeField] private GameObject openingRoom;

        internal DialogueRunner DialogueRunner => dialogueRunner;
        internal OpeningTutorial OpeningTutorial { get; private set; }
        private EndingSequence endingSequence;
        private Coroutine doorDialogue;
        private readonly Queue<(int day, string node)> pendingStoryDialogue = new();
        private readonly HashSet<string> playedStoryDialogue = new();
        private Coroutine storyDialogue;
        [field: SerializeField] public GameObject SisterObj { get; private set; }

        public event Action OnDayChanged; // <= 자는 동안 발생한 것들 여기서 발행

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                OpeningTutorial = GetComponent<OpeningTutorial>();
                endingSequence = GetComponent<EndingSequence>();
                OnDayChanged += SoundEvent;
            }
            else
            {
                Destroy(gameObject);
            }

            Survey.ResetTodaySurvey();
        }

        private IEnumerator Start()
        {
            DataManager.Instance.Register(this);
            if (dialogueRunner != null)
            {
                dialogueRunner.onNodeComplete?.AddListener(HandleStoryNodeCompleted);
                dialogueRunner.onNodeStart?.AddListener(HandleStoryNodeStarted);
            }

            UIManager.NextDayFadeInOutUI.SetDayLabel($"{CurrentDay}일차");
            MailObj.MailBoxController.MailMainText.SetText("아이템이 더 이상 없는 거 같다..");

            yield return null;

            if (CurrentDay == 0 && openingRoom != null)
            {
                PlayOpening();
            }
            else if (CurrentDay == EndingDay)
            {
                PlayDayStartDialogue();
            }
            else if (CurrentDay > 0 && CurrentDay < DailySurveyList.Length)
            {
                var anomaly = DailySurveyList[CurrentDay].weridEvent;
                WeirdEventManager.HasWeirdEvent = anomaly != null;
                WeirdEventManager.ReplaceAndStartEvent(anomaly);
                PlayDayStartDialogue();
            }
        }

        private void PlayOpening()
        {
            RoomViewController.ShowRoom(openingRoom);
            if (TryPlayDialogue("Intro_Opening"))
                OpeningTutorial?.Begin();
        }

        private void HandleStoryNodeStarted(string nodeName)
        {
            if (nodeName == "Intro_Siren")
                GameManager.Instance.AudioPlayer.PlaySFX(Sound.Siren);
        }

        private void OnDestroy()
        {
            OnDayChanged -= SoundEvent;

            if (dialogueRunner != null)
            {
                dialogueRunner.onNodeComplete?.RemoveListener(HandleStoryNodeCompleted);
                dialogueRunner.onNodeStart?.RemoveListener(HandleStoryNodeStarted);
            }

            if (DataManager.Instance != null)
                DataManager.Instance.Unregister(this);
        }

        public void ContinueNextDay()
        {
            if (endingSequence != null && CurrentDay >= EndingDay)
                return;

            if (!Survey.HasCompletedSurvey)
            {
                UIManager.MessageUI.SetUI("자기 전 모든 설문조사에 응시해야 합니다.");
                return;
            }

            Survey.ResetWarning();
            Survey.ResultSurvey(TodaySurveies.list);
            bool diedFromAnomaly = Survey.DiedFromAnomaly;
            CurrentDay++;

#if UNITY_EDITOR
            Debug.Log($"현재 {CurrentDay}일차");
#endif

            foreach (var d in Resources.DeliveryItemDict)
            {
                Resources.AddMailItem(d.Key, d.Value);
            }

            //MailObj.InitItem(Resources.DeliveryItemDict);
            Resources.ClearDeliveryDict();
            bool enteringEnding = endingSequence != null && CurrentDay == EndingDay;
            if (!enteringEnding)
            {
                Survey.ResetTodaySurvey();
                Survey.InitSurveyQuiz();
            }

            DHM_gameManager.OnClickNextDayButton();

            UIManager.NextDayFadeInOutUI.Fade(1f, 1f, 1.25f, $"{CurrentDay}일차", () =>
            {
                if (!Survey.IsDead && !enteringEnding)
                    ResetAndInvokeWeirdEvent();
            }, Color.white, () =>
            {
                if (!Survey.IsDead)
                    return;

                var death = DailySurveyList[CurrentDay - 1].deathSequence;
                if ((diedFromAnomaly || enteringEnding) && (death == null || death.clip == null))
                {
                    DeathSequence.ShowGameOver(diedFromAnomaly ? DeathSequence.AnomalyCause : death?.deadCause);
                    return;
                }

                if (death == null)
                    return;

                RoomViewController.Arrows.SetActive(false);
                UIManager.InventoryUI.InventoryOnBtn.gameObject.SetActive(false);
                DeathSequence.Play(death.nodeName, death.deadCause, death.clip, diedFromAnomaly);
            }, onFadeComplete: PlayDayStartDialogue);

            OnDayChanged?.Invoke();

            if (!Survey.IsDead) // 죽었으면 초기화된 세이브 유지
                DataManager.Instance.SaveAllData();
        }

        private void SoundEvent()
        {
            switch (CurrentDay)
            {
                case 1:
                    AudioPlayer.PlaySFX(Sound.Drop);
                    break;
            }
        }

        private void ResetAndInvokeWeirdEvent()
        {
            if (CurrentDay == 14 && !DHM_gameManager.Sister.IsDead) // 마지막날 여동생이 살아있으면 무조권 발생
            {
                WeirdEventManager.HasWeirdEvent = true;
                WeirdEventManager.ReplaceAndStartEvent(DailySurveyList[CurrentDay].weridEvent);
                return;
            }

            foreach (var result in Survey.NormalReward)
            {
                if (result.InvokeEvent)
                {
                    if (!result.InvokeEvent)
                    {
                        continue;
                    }

                    if (CurrentDay < 0 || CurrentDay >= DailySurveyList.Length)
                    {
                        break;
                    }

                    WeirdEventManager.HasWeirdEvent = true;
                    WeirdEventManager.ReplaceAndStartEvent(DailySurveyList[CurrentDay].weridEvent);

                    break;
                }
                else
                {
                    WeirdEventManager.HasWeirdEvent = false;
                    WeirdEventManager.EndEvents();
                }
            }

            Survey.ResetNormalRewardResult();
        }

        private void PlayDayStartDialogue()
        {
            if (endingSequence != null && CurrentDay == EndingDay)
            {
                if (!DHM_gameManager.Player.IsDead && Resources.Life > 0)
                    PlayEnding(DHM_gameManager.Sister.IsDead);
                return;
            }

            TryPlayDialogue($"Day{CurrentDay:00}_Start");
        }

        private void HandleStoryNodeCompleted(string nodeName)
        {
            if ((CurrentDay != 1 && CurrentDay != 4) || nodeName != $"Day{CurrentDay:00}_Start" || doorDialogue != null)
                return;

            doorDialogue = StartCoroutine(PlayDoorDialogueWhenViewed(CurrentDay));
        }

        private IEnumerator PlayDoorDialogueWhenViewed(int day)
        {
            while (CurrentDay == day)
            {
                yield return null;

                var room = RoomViewController.CurrentRoom;
                if (CurrentDay == day && room != null && room.TryGetComponent<DoorRoom>(out _) &&
                    TryPlayDialogue($"Day{day:00}_Door"))
                {
                    break;
                }
            }

            doorDialogue = null;
        }

        internal void QueueStoryDialogue(string nodeName)
        {
            if (dialogueRunner == null || dialogueRunner.YarnProject?.NodeNames.Contains(nodeName) != true ||
                !playedStoryDialogue.Add(nodeName))
                return;

            pendingStoryDialogue.Enqueue((CurrentDay, nodeName));
            if (storyDialogue == null)
                storyDialogue = StartCoroutine(PlayQueuedStoryDialogue());
        }

        private IEnumerator PlayQueuedStoryDialogue()
        {
            while (pendingStoryDialogue.Count > 0)
            {
                yield return null;
                if (dialogueRunner.IsDialogueRunning)
                    continue;

                var (day, node) = pendingStoryDialogue.Dequeue();
                if (day == CurrentDay)
                    TryPlayDialogue(node);
                else
                    playedStoryDialogue.Remove(node);
            }

            storyDialogue = null;
        }

        private void PlayEnding(bool sisterDied)
        {
            var finalSurvey = DailySurveyList[EndingDay - 1];
            endingSequence.Play(sisterDied, finalSurvey.weridEvent, finalSurvey.deathSequence?.clip);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal int LastDebugDay => EndingDay;
        internal bool DebugEndingRunning => endingSequence != null && endingSequence.IsPlaying;
        internal bool HasDebugEnding => endingSequence != null;

        internal void GoToDebugDay(int day, bool? forceBadEnding = null)
        {
            CurrentDay = day;
            pendingStoryDialogue.Clear();
            playedStoryDialogue.Clear();
            UIManager.NextDayFadeInOutUI.SetDayLabel($"{day}일차");
            CurrentSurvey = null;
            Survey.IsDead = false;
            Survey.ResetNormalRewardResult();
            WeirdEventManager.HasWeirdEvent = false;
            WeirdEventManager.EndEvents();

            if (day < EndingDay)
            {
                Survey.ResetTodaySurvey();
                Survey.InitSurveyQuiz();
            }

            OnDayChanged?.Invoke();
            if (day == EndingDay && endingSequence != null)
                PlayEnding(forceBadEnding ?? DHM_gameManager.Sister.IsDead);
            else if (day == 0 && openingRoom != null)
                PlayOpening();
            else
                PlayDayStartDialogue();
        }
#endif

        public void PlaySisterInteractionDialogue()
        {
            if (DHM_gameManager?.Sister?.IsDead == true)
                return;

            TryPlayDialogue($"Day{CurrentDay:00}_Interact");
        }

        internal bool TryPlayDialogue(string nodeName)
        {
            if (dialogueRunner == null || dialogueRunner.IsDialogueRunning)
                return false;

            if (dialogueRunner.YarnProject?.NodeNames.Contains(nodeName) != true)
                return false;

            dialogueRunner.StartDialogue(nodeName).Forget();
            return true;
        }


        public void SaveData(SaveFile file)
        {
            file.gameData.currentDay = CurrentDay;
            file.gameData.warning = Survey.WarningCount;
        }

        public void LoadData(SaveFile file)
        {
            CurrentDay = file.gameData.currentDay;
            Survey.WarningCount = file.gameData.warning;

            if (CurrentDay < EndingDay)
            {
                Survey.ResetTodaySurvey();
                Survey.InitSurveyQuiz();
            }
        }
    }
}
