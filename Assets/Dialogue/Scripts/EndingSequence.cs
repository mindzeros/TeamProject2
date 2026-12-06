using System.Collections;
using DG.Tweening;
using KDH.Scripts;
using KDH.Scripts.Systems.Data;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class EndingSequence : MonoBehaviour
{
    [SerializeField] private GameObject bedView;
    [SerializeField] private GameObject doorView;
    [SerializeField] private SpriteRenderer sisterRenderer;
    [SerializeField] private Image backdrop;
    [SerializeField] private CanvasGroup endingCard;
    [SerializeField] private TMP_Text endingTitle;

    private GameManager manager;
    private bool playing;
    private bool anomalyMissed;
    private GameObject endingAnomaly;

    internal bool IsPlaying => playing;

    internal void Play(bool sisterDied, GameObject anomaly, AnimationClip anomalyDeathClip)
    {
        if (playing)
            return;

        playing = true;
        endingAnomaly = anomaly;
        manager = GetComponent<GameManager>();
        manager.RoomViewController.SetMoveable(false);
        StartCoroutine(Run(sisterDied, anomalyDeathClip));
    }

    private IEnumerator Run(bool sisterDied, AnimationClip anomalyDeathClip)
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
            manager.RoomViewController.ShowRoom(doorView);
            backdrop.color = new Color(1f, 0.96f, 0.84f, 0f);
            yield return FadeBackdrop(0.35f, 0.45f);
            yield return PlayNode("Day15_BunkerDoor");
        }
        else
        {
            manager.DialogueRunner.onNodeStart.AddListener(HandleAnomalyNode);
            yield return PlayNode("Day15_HayeonAlive");
            manager.DialogueRunner.onNodeStart.RemoveListener(HandleAnomalyNode);
            StopAnomaly();
        }

        if (anomalyMissed)
        {
            yield return PlayAnomalyDeath(anomalyDeathClip);
            StopAnomaly();
            DeathSequence.ShowGameOver(DeathSequence.AnomalyCause);
            yield break;
        }

        yield return FadeToBlack(0.5f);
        StopAnomaly();
        yield return new WaitForSecondsRealtime(2f);
        yield return PlayNode(sisterDied ? "Day15_LabBad" : "Day15_LabNormal", fadeLabBackdrop: true);

        if (sisterDied)
            yield return PlayNode("Day15_BadBlackout");

        yield return ShowCard(sisterDied ? "배드 엔딩" : "노말 엔딩", 2f);
        DataManager.Instance.ResetData();
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator PlayAnomalyDeath(AnimationClip clip)
    {
        bool finished = false;
        if (manager.DeathSequence != null && manager.DeathSequence.TryPlayEffectOnly(clip, () => finished = true))
        {
            yield return new WaitUntil(() => finished);
        }
        else
        {
            StartAnomaly();
            sisterRenderer.enabled = true;
            yield return new WaitForSecondsRealtime(0.6f);
        }

        backdrop.color = Color.black;
        yield return new WaitForSecondsRealtime(0.35f);
    }

    private IEnumerator ShowCard(string text, float holdSeconds)
    {
        endingTitle.text = text;
        endingCard.alpha = 0f;
        endingCard.gameObject.SetActive(true);
        yield return endingCard.DOFade(1f, 0.65f).SetUpdate(true).WaitForCompletion();
        yield return new WaitForSecondsRealtime(holdSeconds);
        yield return endingCard.DOFade(0f, 0.4f).SetUpdate(true).WaitForCompletion();
    }

    private IEnumerator PlayNode(string node, bool fadeLabBackdrop = false)
    {
        var runner = manager.DialogueRunner;
        while (runner.IsDialogueRunning)
            yield return null;

        bool complete = false;
        void MarkComplete()
        {
            if (fadeLabBackdrop)
                backdrop.color = Color.black;
            complete = true;
        }
        runner.onDialogueComplete.AddListener(MarkComplete);
        try
        {
            if (!manager.TryPlayDialogue(node))
            {
                Debug.LogError($"Could not start ending dialogue '{node}'.", this);
                yield break;
            }

            if (fadeLabBackdrop)
                yield return FadeBackdrop(0f, 0.8f);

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

    private IEnumerator FadeToBlack(float duration)
    {
        yield return backdrop.DOColor(Color.black, duration).SetUpdate(true).WaitForCompletion();
    }

    private void StartAnomaly()
    {
        manager.WeirdEventManager.HasWeirdEvent = endingAnomaly != null;
        manager.WeirdEventManager.ReplaceAndStartEvent(endingAnomaly);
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
            StartAnomaly();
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
