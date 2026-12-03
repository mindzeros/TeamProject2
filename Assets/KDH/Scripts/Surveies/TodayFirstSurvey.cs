using UnityEngine;

namespace KDH.Scripts.Surveies
{
    public class TodayFirstSurvey : MonoBehaviour
    {
        public void NextInput()
        {
            if (GameManager.Instance.Survey.IsTodayFirstSurvey)
            {
                GameManager.Instance.Survey.IsTodayFirstSurvey = false;
                GameManager.Instance.Survey.InitSurveyQuiz();
            }
        }
    }
}
