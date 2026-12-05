using KDH.Scripts.Mails;
using KDH.Scripts.Stores;
using KDH.Scripts.Surveies;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using KDH.Scripts.WeirdEvents;
using System;
using System.Collections;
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

        public event Action OnDayChanged; // <= 자는 동안 발생한 것들 여기서 발행

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                OpeningTutorial = GetComponent<OpeningTutorial>();
                endingSequence = GetComponent<EndingSequence>();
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
            WeirdEventManager.ReplaceAndStartEvent(DailySurveyList[CurrentDay].weridEvent);
            UIManager.NextDayFadeInOutUI.DayText.SetText(CurrentDay + "일차");
            MailObj.MailBoxController.MailMainText.SetText("아이템이 더 이상 없는 거 같다..");

            if (CurrentDay != 0 || openingRoom == null)
                yield break;

            yield return null;
            PlayOpening();
        }

        private void PlayOpening()
        {
            RoomViewController.ShowRoom(openingRoom);
            if (TryPlayDialogue("Intro_Opening"))
                OpeningTutorial?.Begin();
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
                if (enteringEnding && (death == null || death.clip == null))
                {
                    DeathSequence.ShowGameOver(death?.deadCause);
                    return;
                }

                if (death == null)
                    return;

                RoomViewController.Arrows.SetActive(false);
                UIManager.InventoryUI.InventoryOnBtn.gameObject.SetActive(false);
                DeathSequence.Play(death.nodeName, death.deadCause, death.clip);
            }, onFadeComplete: PlayDayStartDialogue);

            OnDayChanged?.Invoke();
            DataManager.Instance.SaveAllData();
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

        private void PlayEnding(bool sisterDied)
        {
            endingSequence.Play(sisterDied, DailySurveyList[EndingDay - 1].weridEvent);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal int LastDebugDay => EndingDay;
        internal bool DebugEndingRunning => endingSequence != null && endingSequence.IsPlaying;
        internal bool HasDebugEnding => endingSequence != null;

        internal void GoToDebugDay(int day, bool? forceBadEnding = null)
        {
            CurrentDay = day;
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

            Survey.ResetTodaySurvey();
            Survey.InitSurveyQuiz();
        }
    }
}
