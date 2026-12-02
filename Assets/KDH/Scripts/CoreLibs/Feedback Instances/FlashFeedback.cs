using UnityEngine;

namespace KDH.Scripts.CoreLibs
{
    public class FlashFeedback : AbstractFeedback
    {
        [SerializeField] private GameObject effectPrefab;

        public override void CreateFeedback()
        {
            Instantiate(effectPrefab);
        }

        public override void FinishFeedback()
        {

        }
    }
}
