using Cysharp.Threading.Tasks;
using System;
using Unity.Cinemachine;
using UnityEngine;

namespace KDH.Scripts.CoreLibs
{
    public class ImpulseFeedback : AbstractFeedback
    {
        [SerializeField] private CinemachineImpulseSource impulser;
        [SerializeField] private float delayTime;
        private bool _isRunning;

        public override void CreateFeedback()
        {
            _isRunning = true;
            Impulse().Forget();
        }

        public override void FinishFeedback()
        {
            _isRunning = false;
        }

        private async UniTask Impulse()
        {
            try
            {
                while (_isRunning)
                {
                    impulser.GenerateImpulse();
                    await UniTask.WaitForSeconds(delayTime);
                }
            }
            catch (Exception)
            {
                FinishFeedback();
            }
        }
    }
}
