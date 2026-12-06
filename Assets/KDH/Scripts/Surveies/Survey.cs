using KDH.Scripts.Rooms;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using Yarn.Unity;

namespace KDH.Scripts.Surveies
{
    public class Survey : MonoBehaviour, ISaveable
    {
        private const string SurveyInterruptionShakeCommand = "shake_survey_interruption";

        [field: SerializeField] public SurveyUI SurveyUI { get; private set; }
        [field: SerializeField] public Room[] Rooms { get; private set; }
        [field: SerializeField] public Transform ExceptionSurveySpawnTrm { get; private set; }
        [SerializeField] private GameObject noticeBtn;
        [SerializeField] private GameManager _gameManager;

        public bool HasCompletedSurvey { get; private set; }
        public int CompletedSurveyCount { get; private set; }
        public event Action OnSurveyCompleted;
        [field: SerializeField] public int WarningCount { get; set; } = 0;
        public bool IsDead { get; set; }
        internal bool DiedFromAnomaly { get; private set; }
        public bool IsTodayFirstSurvey { get; set; }

        private readonly List<NormalAnswer> _normalAnswers = new();
        private readonly List<NormalReward> _normalReward = new();
        public IReadOnlyList<NormalReward> NormalReward => _normalReward;

        private int _currentSurveyIndex;
        private bool _myAnswer;
        private bool day04InterruptionPlayed;
        private bool day04AnomalyAnswerAccepted;

        private bool IsDay04AnomalyQuestion =>
            _gameManager.CurrentDay == 4 && !IsTodayFirstSurvey && !HasCompletedSurvey &&
            _currentSurveyIndex == _gameManager.TodaySurveies.list.Count &&
            _gameManager.CurrentSurvey?.weirdQuiz == true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private bool skippedForDebug;
#endif

        private void Start()
        {
            SurveyUI.YesBtn.onClick.AddListener(AdvanceAfterAnswer);
            SurveyUI.IdkBtn.onClick.AddListener(AdvanceAfterAnswer);
            SurveyUI.NoBtn.onClick.AddListener(AdvanceAfterAnswer);
            if (_gameManager.DialogueRunner != null)
                _gameManager.DialogueRunner.AddCommandHandler(SurveyInterruptionShakeCommand, ShakeSurveyInterruption);

            //InitSurveyQuiz();
        }

        private void OnDestroy()
        {
            SurveyUI.YesBtn.onClick.RemoveListener(AdvanceAfterAnswer);
            SurveyUI.IdkBtn.onClick.RemoveListener(AdvanceAfterAnswer);
            SurveyUI.NoBtn.onClick.RemoveListener(AdvanceAfterAnswer);
            if (_gameManager.DialogueRunner != null)
                _gameManager.DialogueRunner.RemoveCommandHandler(SurveyInterruptionShakeCommand);
        }

        private void AdvanceAfterAnswer()
        {
            if (IsTodayFirstSurvey)
            {
                IsTodayFirstSurvey = false;
                InitSurveyQuiz();
                return;
            }

            if (IsDay04AnomalyQuestion && !day04AnomalyAnswerAccepted)
                return;

            InitSurveyQuiz();
        }

        private void ShakeSurveyInterruption()
        {
            const float duration = 0.35f;
            var impulse = new CinemachineImpulseDefinition
            {
                ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump,
                ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
                ImpulseDuration = duration,
            };
            impulse.CreateEvent(Vector3.zero, new Vector3(0.12f, 0.07f, 0f));

            var app = SurveyUI.TargetApplication;
            if (app != null && app.activeInHierarchy && app.transform is RectTransform window)
                window.DOShakeAnchorPos(duration, new Vector2(14f, 7f), 12).SetLink(app);
        }

        public void ResultSurvey(List<SurveyQuizSO> surveys)
        {
            DiedFromAnomaly = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (skippedForDebug)
                return;
#endif
            CalcurateMonney(surveys);
            GetWarning();
            GetDamage();
        }

        private void CalcurateMonney(List<SurveyQuizSO> surveys)
        {
            foreach (var survey in surveys) // 돈 주기 부분
            {
                for (int i = 0; i < survey.normalAnswerReward.Length; i++)
                {
                    if (survey.normalAnswerReward[i].answer == _normalAnswers[i])
                    {
                        _gameManager.Resources.GetCredit(survey.normalAnswerReward[i].credit);
                        break;
                    }
                }
            }
        }

        public void ResetWarning()
        {
            if (_gameManager.CurrentDay != 0 && _gameManager.CurrentDay % 3 == 0)
            {
#if UNITY_EDITOR
                Debug.Log("경고 초기화");
# endif
                WarningCount = 0;
            }
        }

        private void GetWarning()
        {
            int warningCount = 0;

            foreach (var answer in _normalAnswers)
            {
                if (answer == NormalAnswer.Idk)
                {
                    warningCount++;
                }
            }

            if (warningCount >= 4)
            {
#if UNITY_EDITOR
                Debug.Log("경고 먹음, 모르겠음을 선택한 횟수: " + warningCount);
# endif
                WarningCount++;
            }

            if (WarningCount != 0 && WarningCount % 2 == 0)
            {
                _gameManager.Resources.SubstractLife(1);
#if UNITY_EDITOR
                Debug.Log("경고가 2번 쌓여서 데미지 줌");
# endif
            }
        }

        private void GetDamage()
        {
            // 데미지 부분
            bool surveyAnswer = _gameManager.WeirdEventManager.HasWeirdEvent;
            bool playerAnswer = _myAnswer;

            if (playerAnswer == true && surveyAnswer == false)
            {
# if UNITY_EDITOR
                Debug.Log("있다고 했는데 없음");
# endif
                _gameManager.Resources.SubstractLife(_gameManager.DailySurveyList[_gameManager.CurrentDay].damage);
            }
            else if (playerAnswer == false && surveyAnswer == true)
            {
# if UNITY_EDITOR
                Debug.Log("없다고 헀는데 있음");
# endif
                IsDead = true;
                DiedFromAnomaly = true;
                DataManager.Instance.ResetData();
                GameManager.Instance.UIManager.HealthText.ChangeHealthText(0);
            }

            if (_gameManager.Resources.Life <= 0)
            {
# if UNITY_EDITOR
                Debug.Log("기회를 모두 소진하여 사망");
# endif
                IsDead = true;
                DataManager.Instance.ResetData();
            }
        }


        public void GetNormalSuveyResult(NormalSurveyTypeHandler type)
        {
            if (IsTodayFirstSurvey || IsDay04AnomalyQuestion)
            {
                return;
            }

            _normalAnswers.Add(type.NormalAnswer);

            foreach (var result in GameManager.Instance.CurrentSurvey.normalAnswerReward)
            {
                if (result.answer == type.NormalAnswer)
                    _normalReward.Add(result);
            }

            GameManager.Instance.AudioPlayer.PlaySFX(Sound.MouseClick);
        }

        // UnityEvent에서 호출
        public void GetWeridSurveyResult(bool value)
        {
            SurveyQuizSO currentSurvey = _gameManager.CurrentSurvey;
            if (HasCompletedSurvey || currentSurvey == null || !currentSurvey.weirdQuiz)
                return;

            if (IsDay04AnomalyQuestion)
            {
                if (_gameManager.DialogueRunner != null && _gameManager.DialogueRunner.IsDialogueRunning)
                    return;

                if (!day04InterruptionPlayed)
                {
                    day04InterruptionPlayed = true;
                    if (_gameManager.TryPlayDialogue("Day04_SurveyInterrupted"))
                        return;
                }

                day04AnomalyAnswerAccepted = true;
            }

            _myAnswer = value;
            GameManager.Instance.AudioPlayer.PlaySFX(Sound.MouseClick);
        }

        private void ResetSurveyResult()
        {
            _normalAnswers.Clear();
        }

        public void ResetNormalRewardResult()
        {
            _normalReward.Clear();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal bool SkipRemainingForDebug()
        {
            if (HasCompletedSurvey || _gameManager.CurrentDay >= _gameManager.DailySurveyList.Length)
                return false;

            skippedForDebug = true;
            ResetNormalRewardResult();
            foreach (var mission in ExceptionSurveySpawnTrm.GetComponentsInChildren<AbstractSurveyMission>(true))
                mission.SkipForDebug();

            IsTodayFirstSurvey = false;
            _currentSurveyIndex = _gameManager.TodaySurveies.list.Count;
            CompletedSurveyCount = _currentSurveyIndex;
            CompleteSurvey();
            OnSurveyCompleted?.Invoke();
            return true;
        }
#endif

        public void ResetTodaySurvey()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            skippedForDebug = false;
#endif
            HasCompletedSurvey = false;
            day04InterruptionPlayed = false;
            day04AnomalyAnswerAccepted = false;
            _currentSurveyIndex = 0;
            CompletedSurveyCount = 0;
            IsTodayFirstSurvey = true;

            if (_gameManager.CurrentDay >= _gameManager.DailySurveyList.Length)
            {
                Debug.Log("더 이상 설문조사가 없습니다.");
                return;
            }

            _gameManager.TodaySurveies = _gameManager.DailySurveyList[_gameManager.CurrentDay];
            ResetSurveyResult();
        }

        public void InitSurveyQuiz()
        {
            if (_currentSurveyIndex > 0)
            {
                CompletedSurveyCount = _currentSurveyIndex;
                OnSurveyCompleted?.Invoke();
            }

            if (IsTodayFirstSurvey)
            {
                SurveyUI.QuizText.SetText("설문조사 시작하기");
                
                if (GameManager.Instance.CurrentDay >= 5)
                    noticeBtn.SetActive(true);
                
                SurveyUI.YesBtn.gameObject.SetActive(true);
                SurveyUI.IdkBtn.gameObject.SetActive(false);
                SurveyUI.NoBtn.gameObject.SetActive(false);
                return;
            }

            noticeBtn.SetActive(false);

            if (_currentSurveyIndex >= _gameManager.TodaySurveies.list.Count ||
                _gameManager.CurrentDay >= _gameManager.DailySurveyList.Length)
            {
                CompleteSurvey();
                return;
            }

            if (!SurveyUI.YesBtn.gameObject.activeSelf)
                SurveyUI.YesBtn.gameObject.SetActive(true);
            if (!SurveyUI.NoBtn.gameObject.activeSelf)
                SurveyUI.NoBtn.gameObject.SetActive(true);

            _gameManager.CurrentSurvey = _gameManager.TodaySurveies.list[_currentSurveyIndex];
            SurveyQuizSO surveyData = _gameManager.CurrentSurvey;

            SurveyUI.QuizText.SetText(surveyData.mainQuizText);

            if (!surveyData.weirdQuiz)
                SurveyUI.SetChooseBtn(surveyData.normalAnswerReward);
            else
                SurveyUI.SetChooseBtn(surveyData.weirdAnswerReward);

            if (surveyData.hasMission)
                Instantiate(surveyData.surveyMission, ExceptionSurveySpawnTrm);

            _currentSurveyIndex++;
        }

        private void CompleteSurvey()
        {
            if (HasCompletedSurvey)
                return;

            HasCompletedSurvey = true;
            noticeBtn.SetActive(false);
            SurveyUI.QuizText.SetText("모든 설문을 조사함");
            SurveyUI.YesBtn.gameObject.SetActive(false);
            SurveyUI.IdkBtn.gameObject.SetActive(false);
            SurveyUI.NoBtn.gameObject.SetActive(false);

            if (day04AnomalyAnswerAccepted)
                _gameManager.TryPlayDialogue("Day04_AfterSurvey");
        }

        public void SaveData(SaveFile file) => file.gameData.warning = WarningCount;
        public void LoadData(SaveFile file) => WarningCount = file.gameData.warning;
    }
}
