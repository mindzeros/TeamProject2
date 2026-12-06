using KDH.Scripts;
using KDH.Scripts.CoreLibs;
using System.Collections;
using UnityEngine;

public class JumpScareFeedback : AbstractFeedback
{
    [SerializeField] private Sound sound;
    [SerializeField] private float firstDelay;

    public override void CreateFeedback()
    {
        StartCoroutine(PlaySound());
    }

    public override void FinishFeedback()
    {

    }

    private IEnumerator PlaySound()
    {
        yield return new WaitForSeconds(firstDelay);
        GameManager.Instance.AudioPlayer.PlaySFX(sound);
    }
}
