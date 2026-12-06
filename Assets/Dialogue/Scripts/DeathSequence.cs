using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using KDH.Scripts.Systems;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Yarn.Unity;

public sealed class DeathSequence : MonoBehaviour
{
    internal const string AnomalyCause = "이상현상";

    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private DeathEffect deathEffect;
    [FormerlySerializedAs("blackoutHold")]
    [SerializeField] private float blackoutSeconds = 0.35f;
    [SerializeField] private DeathClips clips;

    public UnityEvent OnPlayScene { get; private set; } = new();

    [Serializable]
    private class DeathClips
    {
        public AnimationClip nightVision;
        public AnimationClip drowning;
    }

    public static string LastDeathCause { get; private set; }

    public void PlayNightVision()
    {
        Play("Death_NightVision", "야간투시", clips.nightVision, diedFromAnomaly: true);
    }

    public void Play(string nodeName, string deathCause, AnimationClip clip, bool diedFromAnomaly = false)
    {
        if (!isActiveAndEnabled || deathScreen.activeSelf) return;

        if (clip == null)
        {
            Debug.LogError($"{deathCause} 연출이 등록되지 않음", this);
            return;
        }

        if (!dialogueRunner.YarnProject.NodeNames.Contains(nodeName))
        {
            Debug.LogError($"{nodeName} 노드가 존재하지 않음", this);
            return;
        }

        RunCutscene(nodeName, clip, diedFromAnomaly).Forget();
    }

    private async YarnTask RunCutscene(string nodeName, AnimationClip clip, bool diedFromAnomaly)
    {
        deathScreen.SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(blackoutSeconds), ignoreTimeScale: true);

        await dialogueRunner.StartDialogue(nodeName);
        await dialogueRunner.DialogueTask;

        OnPlayScene?.Invoke();
        deathEffect.Play(clip, () =>
        {
            string transitionMessage = diedFromAnomaly ? AnomalyCause : null;
            SceneLoadManager.Instance.ChangeScene(1, 1, 1, Color.black, "MainMenu", transitionMessage).Forget();
        });
    }

    internal bool TryPlayEffectOnly(AnimationClip clip, Action onFinished)
    {
        if (clip == null || !isActiveAndEnabled || deathScreen.activeSelf)
            return false;

        deathScreen.SetActive(true);
        deathEffect.Play(clip, () =>
        {
            deathScreen.SetActive(false);
            onFinished();
        });
        return true;
    }

    public static void ShowGameOver(string cause)
    {
        LastDeathCause = cause;
        SceneManager.LoadScene("GameOver");
    }

    internal static string ConsumeDeathCause()
    {
        string cause = LastDeathCause;
        LastDeathCause = null;
        return cause;
    }
}
