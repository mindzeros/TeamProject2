using KDH.Scripts;
using KDH.Scripts.Applications;
using KDH.Scripts.UIs;
using System;
using UnityEngine;
using UnityEngine.UI;

public class NoticeUI : MonoBehaviour, IApplicable
{
    [field: SerializeField] public GameObject TargetApplication { get; set; }

    [field: SerializeField] public GameObject WorkApp { get; set; }

    public GameObject GameObject => gameObject;
    [SerializeField] private ApplicationController _applicationController;
    [SerializeField] private GameObject notebookApp;
    [SerializeField] private PopUpUIMotion popUIMotionUIMotion;
    [SerializeField] private Button _onBtnInSurvey;
    [SerializeField] private Button _activeButton;
    [SerializeField] private Button _normalizeButton;
    [SerializeField] private Button _closeButton;

    public event Action OnChangeActive;

    void Start()
    {
        OnChangeActive += popUIMotionUIMotion.ActiveAnimation;

        TargetApplication.SetActive(true); // <= 이부분 초기화 시작하면 자동으로 끄고 시작할려고 추가한 부분
        OnChangeActive?.Invoke(); // <= 이부분 초기화 시작하면 자동으로 끄고 시작할려고 추가한 부분

        //_backgroundBtn.onClick.AddListener(ActiveTrue);
        //_backgroundBtn.onClick.AddListener(HandleChangeActive);
        _onBtnInSurvey.onClick.AddListener(ActiveTrue);
        _onBtnInSurvey.onClick.AddListener(HandleChangeActive);
        _activeButton.onClick.AddListener(ActiveTrue);
        _activeButton.onClick.AddListener(HandleChangeActive);
        _normalizeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.AudioPlayer.PlaySFX(Sound.MouseClick);
            popUIMotionUIMotion.NormalizeAnimation();
        });
        _closeButton.onClick.AddListener(ActiveFalse);
        _closeButton.onClick.AddListener(HandleChangeActive);
    }

    void OnDestroy()
    {
        OnChangeActive -= popUIMotionUIMotion.ActiveAnimation;

        _onBtnInSurvey.onClick.RemoveAllListeners();
        _activeButton.onClick.RemoveAllListeners();
        _closeButton.onClick.RemoveAllListeners();
    }

    public void ActiveTrueNotebook()
    {
        if (GameManager.Instance.CurrentDay >= 5)
        {
            notebookApp.SetActive(true);
        }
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
}
