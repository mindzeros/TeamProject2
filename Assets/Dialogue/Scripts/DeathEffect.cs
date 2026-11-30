using System;
using UnityEngine;
using UnityEngine.Events;

public sealed class DeathEffect : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private AnimationClip baseClip;
    
    private AnimatorOverrideController controller;
    private Action onDone;

    public void Play(AnimationClip clip, Action onFinished)
    {
        if (controller == null)
        {
            controller = new AnimatorOverrideController(animator.runtimeAnimatorController);
            animator.runtimeAnimatorController = controller;
        }

        controller[baseClip] = clip;
        onDone = onFinished;
        gameObject.SetActive(true);
    }

    public void Finish()
    {
        var done = onDone;
        onDone = null;
        gameObject.SetActive(false);
        done?.Invoke();
    }
}
