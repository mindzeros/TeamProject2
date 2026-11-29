using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class DeathEffect : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private AnimatorOverrideController overrideController;
    private AnimationClip clipToReplace;
    private Action finishAction;

    public void Play(AnimationClip clip, Action onFinished)
    {
        if (overrideController == null)
        {
            var animatorController = animator.runtimeAnimatorController;
            clipToReplace = animatorController.animationClips[0];
            overrideController = new AnimatorOverrideController(animatorController);
            animator.runtimeAnimatorController = overrideController;
        }

        overrideController[clipToReplace] = clip;
        finishAction = onFinished;
        gameObject.SetActive(true);
    }

    public void Finish()
    {
        var onFinished = finishAction;
        finishAction = null;
        gameObject.SetActive(false);
        onFinished?.Invoke();
    }
}
