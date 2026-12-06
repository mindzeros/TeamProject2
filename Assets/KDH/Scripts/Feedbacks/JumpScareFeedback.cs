using KDH.Scripts;
using KDH.Scripts.CoreLibs;

public class JumpScareFeedback : AbstractFeedback
{
    public override void CreateFeedback()
    {
        GameManager.Instance.AudioPlayer.PlaySFX(Sound.JumpScare);
    }

    public override void FinishFeedback()
    {

    }
}
