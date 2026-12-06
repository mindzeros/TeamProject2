using KDH.Scripts.Notebooks;
using TMPro;
using UnityEngine;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Linq;
using KDH.Scripts;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Yarn.Unity;
#endif

public sealed class DebugCommandConsole : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_InputField input;
    [SerializeField] private TMP_Text feedback;
    [SerializeField] private Notebook notebook;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private GameManager manager;
    private Behaviour dialogueKeys;
    private bool roomInputWasEnabled;
    private bool dialogueKeysWereEnabled;
    private bool isOpen;
    private bool executing;
    private GameObject previousSelection;

    private void Awake()
    {
        manager = GetComponent<GameManager>();
        dialogueKeys = manager.DialogueRunner.GetComponentInChildren<Yarn.Unity.LineAdvancerInput.KeyCodes>(true);
        input.onSubmit.AddListener(Submit);
        input.onValidateInput += ValidateCharacter;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (executing || Keyboard.current?.backquoteKey.wasPressedThisFrame != true)
            return;

        if (isOpen)
            Close(restoreSelection: true);
        else
            Open();
    }

    private void OnDestroy()
    {
        if (input != null)
        {
            input.onSubmit.RemoveListener(Submit);
            input.onValidateInput -= ValidateCharacter;
        }

        if (isOpen)
            Close(restoreSelection: false);
    }

    private void Open()
    {
        isOpen = true;
        previousSelection = EventSystem.current?.currentSelectedGameObject;
        roomInputWasEnabled = manager.RoomViewController.enabled;
        manager.RoomViewController.enabled = false;
        if (dialogueKeys != null)
        {
            dialogueKeysWereEnabled = dialogueKeys.enabled;
            dialogueKeys.enabled = false;
        }

        panel.SetActive(true);
        input.SetTextWithoutNotify(string.Empty);
        ShowFeedback(string.Empty);
    }

    private void Close(bool restoreSelection)
    {
        isOpen = false;
        if (input != null)
            input.DeactivateInputField();
        if (panel != null)
            panel.SetActive(false);
        if (manager != null && manager.RoomViewController != null)
            manager.RoomViewController.enabled = roomInputWasEnabled;
        if (dialogueKeys != null)
            dialogueKeys.enabled = dialogueKeysWereEnabled;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(restoreSelection && previousSelection != null && previousSelection.activeInHierarchy
                ? previousSelection
                : null);
    }

    private static char ValidateCharacter(string text, int index, char character)
        => character == (char)96 || character == '~' ? '\0' : character;

    private void Submit(string value)
    {
        if (executing || !isOpen)
            return;

        if (manager.DebugEndingRunning)
        {
            ShowFeedback("Commands are unavailable while an ending is playing.");
            return;
        }

        string[] parts = value.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            ShowFeedback("Enter a test command.");
            return;
        }

        string command = parts[0].ToLowerInvariant();
        string argument = parts.Length > 1 ? parts[1].Trim() : string.Empty;
        switch (command)
        {
            case "day":
                if (!int.TryParse(argument, out int day) || day < 0 || day > manager.LastDebugDay)
                    ShowFeedback($"Enter a day from 0 to {manager.LastDebugDay}.");
                else
                    Execute(() => manager.GoToDebugDay(day), closeNotebook: true).Forget();
                break;
            case "node":
                string node = manager.DialogueRunner.YarnProject?.NodeNames.FirstOrDefault(
                    name => string.Equals(name, argument, StringComparison.OrdinalIgnoreCase));
                if (node == null)
                    ShowFeedback($"Yarn node not found: {argument}");
                else
                    Execute(() => manager.TryPlayDialogue(node)).Forget();
                break;
            case "ending":
                if (!manager.HasDebugEnding)
                    ShowFeedback("No ending is configured for this scene.");
                else if (argument.Equals("normal", StringComparison.OrdinalIgnoreCase) ||
                         argument.Equals("bad", StringComparison.OrdinalIgnoreCase))
                    Execute(() => manager.GoToDebugDay(manager.LastDebugDay, argument.Equals("bad", StringComparison.OrdinalIgnoreCase)),
                        closeNotebook: true).Forget();
                else
                    ShowFeedback("Use ending normal or ending bad.");
                break;
            case "skip":
                if (argument.Length > 0)
                    ShowFeedback("Type skip without arguments to finish today's survey.");
                else if (manager.Survey.SkipRemainingForDebug())
                    Close(restoreSelection: false);
                else
                    ShowFeedback("There are no remaining survey questions today.");
                break;
            case "die":
                if (argument.Length > 0)
                    ShowFeedback("Type die without arguments to open Game Over.");
                else
                    Execute(() => DeathSequence.ShowGameOver("디버그 명령어"), closeNotebook: true).Forget();
                break;
            default:
                ShowFeedback("Available commands: day, node, ending, skip, die.");
                break;
        }
    }

    private async YarnTask Execute(Action action, bool closeNotebook = false)
    {
        executing = true;
        Close(restoreSelection: false);

        try
        {
            var runner = manager.DialogueRunner;
            if (runner.IsDialogueRunning)
            {
                await runner.Stop();
                await YarnTask.Yield();
            }

            if (this == null)
                return;
            if (manager.OpeningTutorial != null)
                manager.OpeningTutorial.enabled = false;

            if (closeNotebook && notebook != null)
            {
                while (notebook != null && notebook.IsTransitioning)
                    await YarnTask.Yield();
                if (notebook != null && notebook.MonitorScreen.activeInHierarchy)
                    notebook.HandleChangeActive();
                while (notebook != null && notebook.IsTransitioning)
                    await YarnTask.Yield();
            }

            if (this != null)
                action();
        }
        finally
        {
            executing = false;
        }
    }

    private void ShowFeedback(string message)
    {
        feedback.text = message;
        input.Select();
        input.ActivateInputField();
    }
#endif
}
