using Cysharp.Threading.Tasks;
using KDH.Scripts.Systems;
using KDH.Scripts.Systems.Data;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MainMenuController : MonoBehaviour
{
    [Serializable]
    private class MenuCommand
    {
        public string word;
        public bool canAppearInHints;
        public UnityEvent action;
    }

    [SerializeField] private GameObject menuControls;
    [SerializeField] private TMP_InputField commandInput;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private UnityEngine.UI.Button hintButton;
    [SerializeField] private SettingManager settings;
    [SerializeField] private AudioSource invalidCommandSound;
    [SerializeField] private string gameScene = "InGame";
    [SerializeField] private List<MenuCommand> commands = new();
    [SerializeField, TextArea] private string[] hintLines;

    private void OnEnable()
    {
        commandInput.onSubmit.AddListener(SubmitCommand);
        hintButton.onClick.AddListener(ShowHint);
    }

    private void OnDisable()
    {
        commandInput.onSubmit.RemoveListener(SubmitCommand);
        hintButton.onClick.RemoveListener(ShowHint);
    }

    private void Start()
    {
        commandInput.ActivateInputField();
    }

    private void SubmitCommand(string input)
    {
        var word = input.Trim();
        if (word.Length == 0)
        {
            commandInput.ActivateInputField();
            return;
        }

        var command = commands.Find(entry => string.Equals(entry?.word?.Trim(), word,
            StringComparison.OrdinalIgnoreCase));
        if (command == null)
        {
            dialogueText.text = "존재하지 않는 암호입니다, 다시 입력하세요.";
            invalidCommandSound.Play();
        }
        else
        {
            commandInput.SetTextWithoutNotify(string.Empty);
            command.action?.Invoke();
        }

        commandInput.ActivateInputField();
    }

    public void ShowHint()
    {
        commandInput.ActivateInputField();
        var candidates = commands.FindAll(entry => entry != null && entry.canAppearInHints
            && !string.IsNullOrWhiteSpace(entry.word));

        var word = candidates[UnityEngine.Random.Range(0, candidates.Count)].word.Trim();
        var lines = Array.FindAll(hintLines, template => !string.IsNullOrWhiteSpace(template));

        var line = lines[UnityEngine.Random.Range(0, lines.Length)];
        dialogueText.text = line.Replace("{힌트}", word);
    }

    public void StartGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameScene))
        {
            DataManager.Instance.ResetData();
            SceneLoadManager.Instance.ChangeScene(0.1f, 1, 0, Color.black, gameScene).Forget();
        }
        else
        {
            dialogueText.text = "시작이아되";
        }
    }

    public void ContinueGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameScene))
        {
            SceneLoadManager.Instance.ChangeScene(0.1f, 1, 0, Color.black, gameScene).Forget();
        }
        else
        {
            dialogueText.text = "시작이아되";
        }
    }

    public void OpenSettings()
    {
        menuControls.SetActive(false);
        if (settings.settingPanel != null && !settings.settingPanel.activeSelf)
            settings.ActiveSettingUI();
    }

    public void CloseSettings()
    {
        if (settings.settingPanel != null && settings.settingPanel.activeSelf)
            settings.ActiveSettingUI();
        menuControls.SetActive(true);
        commandInput.ActivateInputField();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
