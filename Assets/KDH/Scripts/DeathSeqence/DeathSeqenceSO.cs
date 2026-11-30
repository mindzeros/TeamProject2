using UnityEngine;

namespace KDH.Scripts.DeadSeqence
{
    [CreateAssetMenu(fileName = "DeadSeqenceData", menuName = "SO/KDH/DeadSeqence")]
    public class DeathSeqenceSO : ScriptableObject
    {
        public string nodeName;
        public string deadCause;
        public AnimationClip clip;
    }
}
