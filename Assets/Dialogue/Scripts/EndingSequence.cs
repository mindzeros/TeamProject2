using System.Collections;
using DG.Tweening;
using KDH.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class EndingSequence : MonoBehaviour
{
    [SerializeField] private GameObject bedView;
    [SerializeField] private SpriteRenderer sisterRenderer;
    [SerializeField] private Image backdrop;
    [SerializeField] private CanvasGroup endingCard;
    [SerializeField] private TMP_Text endingTitle;

    private GameManager manager;
    private bool playing;
    private bool anomalyMissed;

    internal bool IsPlaying => playing;

    internal void Play(bool sisterDied, GameObject anomaly)
    {
        if (playing)
            return;

        playing = true;
        manager = GetComponent<GameManager>();
        manager.RoomViewController.SetMoveable(false);
        StartCoroutine(Run(sisterDied, anomaly));
    }

    private IEnumerator Run(bool sisterDied, GameObject anomaly)
    {
        manager.DialogueRunner.onDialogueComplete.AddListener(HideRoomArrows);
        StopAnomaly();
        manager.RoomViewController.ShowRoom(bedView);
        backdrop.color = Color.black;
        backdrop.gameObject.SetActive(true);
        yield return FadeBackdrop(0f, 0.7f);

        yield return PlayNode("Day15_Start");
        if (sisterDied)
        {
            yield return PlayNode("Day15_HayeonDead");
        }
        else
        {
            yield return PlayNode("Day15_HayeonAlive");
            StartAnomaly(anomaly);
            manager.DialogueRunner.onNodeStart.AddListener(HandleAnomalyNode);
            yield return PlayNode("Day15_AnomalyChoice");
            manager.DialogueRunner.onNodeStart.RemoveListener(HandleAnomalyNode);
            StopAnomaly();

            if (anomalyMissed)
            {
                StartAnomaly(anomaly);
                sisterRenderer.enabled = true;
                yield return new WaitForSecondsRealtime(0.6f);
            }
        }

        yield return FadeBackdrop(1f, 0.5f);
        StopAnomaly();
        yield return new WaitForSecondsRealtime(0.4f);
        yield return backdrop.DOColor(new Color(0.83f, 0.85f, 0.86f), 0.65f).SetUpdate(true).WaitForCompletion();
        yield return PlayNode(sisterDied ? "Day15_LabBad" : "Day15_LabNormal");
        yield return ShowCard(sisterDied);
    }

    private IEnumerator ShowCard(bool sisterDied)
    {
        endingTitle.text = sisterDied ? "배드 엔딩" : "노말 엔딩";
        endingCard.alpha = 0f;
        endingCard.gameObject.SetActive(true);
        yield return endingCard.DOFade(1f, 0.65f).SetUpdate(true).WaitForCompletion();
        yield return new WaitForSecondsRealtime(4f);
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator PlayNode(string node)
    {
        var runner = manager.DialogueRunner;
        while (runner.IsDialogueRunning)
            yield return null;

        bool complete = false;
        void MarkComplete() => complete = true;
        runner.onDialogueComplete.AddListener(MarkComplete);
        try
        {
            if (!manager.TryPlayDialogue(node))
            {
                Debug.LogError($"Could not start ending dialogue '{node}'.", this);
                yield break;
            }

            while (!complete)
                yield return null;
        }
        finally
        {
            if (runner != null)
                runner.onDialogueComplete.RemoveListener(MarkComplete);
        }
    }

    private IEnumerator FadeBackdrop(float alpha, float duration)
    {
        yield return backdrop.DOFade(alpha, duration).SetUpdate(true).WaitForCompletion();
    }

    private void StartAnomaly(GameObject anomaly)
    {
        manager.WeirdEventManager.HasWeirdEvent = anomaly != null;
        manager.WeirdEventManager.ReplaceAndStartEvent(anomaly);
    }

    private void StopAnomaly()
    {
        manager.WeirdEventManager.HasWeirdEvent = false;
        manager.WeirdEventManager.EndEvents();
    }

    private void HandleAnomalyNode(string node)
    {
        if (node == "Day15_AnomalyChoice")
        {
            sisterRenderer.enabled = true;
        }
        else if (node == "Day15_AnomalyMissed" || node == "Day15_AnomalySeen")
        {
            anomalyMissed = node == "Day15_AnomalyMissed";
            StopAnomaly();
        }
    }

    private void HideRoomArrows() => manager.RoomViewController.Arrows.SetActive(false);

    private void OnDestroy()
    {
        if (manager == null || manager.DialogueRunner == null)
            return;

        manager.DialogueRunner.onDialogueComplete.RemoveListener(HideRoomArrows);
        manager.DialogueRunner.onNodeStart.RemoveListener(HandleAnomalyNode);
    }
}
