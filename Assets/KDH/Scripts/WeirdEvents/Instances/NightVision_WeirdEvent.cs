using KDH.Scripts.CoreLibs;
using KDH.Scripts.Rooms;
using System;
using UnityEngine;

namespace KDH.Scripts.WeirdEvents
{
    internal class NightVision_WeirdEvent : AbstractWeirdEvent
    {
        [SerializeField] private FeedbackPlayer _feedbackPlayer;

        public override void OnStartEvent()
        {
            CurtainRoom.S_NightVision = true;
            Subscribe();
        }

        public override void OnEndEvent()
        {
            CurtainRoom.S_NightVision = false;
            CurtainRoom.IsRunning = false;
        }

        private void Subscribe()
        {
            GameManager.Instance.DeathSequence.OnPlayScene.AddListener(_feedbackPlayer.PlayAllFeedback);
        }
    }
}
