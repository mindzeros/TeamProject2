using System;
using KDH.Scripts;
using KDH.Scripts.Notebooks;
using UnityEngine;

public sealed class OpeningTutorial : MonoBehaviour
{
    private enum Step
    {
        Inactive,
        FindBed,
        FindDesk,
        OpenNotebook,
        FinishSurvey,
        ReadyForBed,
        Bedtime
    }

    [SerializeField] private GameObject bedView;
    [SerializeField] private GameObject deskView;
    [SerializeField] private Notebook notebook;

    private GameManager manager;
    private Step step;
    private Action afterBedtime;

    private bool IsNotebookOpen => notebook.MonitorScreen.activeInHierarchy;

    private void Awake()
    {
        manager = GetComponent<GameManager>();
        enabled = false;
    }

    internal void Begin()
    {
        step = Step.FindBed;
        manager.DialogueRunner.onDialogueComplete.AddListener(HideArrowsInNotebook);
        enabled = true;
    }

    private void OnDisable()
    {
        if (manager != null && manager.DialogueRunner != null)
            manager.DialogueRunner.onDialogueComplete.RemoveListener(HideArrowsInNotebook);

        step = Step.Inactive;
        afterBedtime = null;
    }

    private void Update()
    {
        if (manager.DialogueRunner.IsDialogueRunning)
            return;

        switch (step)
        {
            case Step.FindBed when manager.RoomViewController.CurrentRoom == bedView:
                PlayStep("Intro_BedView", Step.FindDesk);
                break;
            case Step.FindDesk when manager.RoomViewController.CurrentRoom == deskView:
                PlayStep("Intro_Desk", Step.OpenNotebook);
                break;
            case Step.OpenNotebook when IsNotebookOpen:
                PlayStep("Intro_Laptop", Step.FinishSurvey);
                break;
            case Step.FinishSurvey when manager.Survey.HasCompletedSurvey:
                PlayStep("Intro_AfterSurvey", Step.ReadyForBed);
                break;
            case Step.Bedtime:
                Action useBed = afterBedtime;
                enabled = false;
                useBed?.Invoke();
                break;
        }
    }

    internal bool CanToggleNotebook(Notebook source)
    {
        if (step == Step.Inactive || source != notebook)
            return true;

        return step != Step.FindBed && step != Step.FindDesk && !manager.DialogueRunner.IsDialogueRunning;
    }

    internal bool TryPlayBedtime(Action useBed)
    {
        if (step == Step.Inactive || !manager.Survey.HasCompletedSurvey)
            return false;

        if (step != Step.ReadyForBed || IsNotebookOpen || manager.DialogueRunner.IsDialogueRunning)
            return true;

        if (!manager.TryPlayDialogue("Intro_Bedtime"))
        {
            enabled = false;
            return false;
        }

        afterBedtime = useBed;
        step = Step.Bedtime;
        return true;
    }

    private void PlayStep(string node, Step next)
    {
        if (manager.TryPlayDialogue(node))
            step = next;
    }

    private void HideArrowsInNotebook()
    {
        if (IsNotebookOpen)
            manager.RoomViewController.Arrows.SetActive(false);
    }
}
