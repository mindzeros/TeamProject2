using KDH.Scripts.DeadSeqence;
using System.Collections.Generic;
using UnityEngine;

namespace KDH.Scripts.Surveies
{
    [CreateAssetMenu(fileName = "DailySurveyList", menuName = "SO/KDH/DailySurveyList")]
    public class DailySurveyListSO : ScriptableObject
    {
        public int damage;
        public GameObject weridEvent;
        public DeathSeqenceSO deathSequence;
        public List<SurveyQuizSO> list = new List<SurveyQuizSO>();
    }
}
