using Cysharp.Threading.Tasks;
using KDH.Scripts.Systems.Data;
using UnityEngine;

namespace KDH.Scripts.Systems
{
    public class MoveSceneBtn : MonoBehaviour
    {
        public void Restart()
        {
            if (DataManager.Instance != null)
                DataManager.Instance.ResetData();

            if (SceneLoadManager.Instance != null)
                SceneLoadManager.Instance.ChangeScene(0, 1, 1, Color.black, "InGame").Forget();

            if (SceneLoadManager.Instance == null)
            {
#if UNITY_EDITOR
                Debug.Log("SceneManager 없음");
#endif
            }
        }

        public void GoMainMenu()
        {
            if (SceneLoadManager.Instance != null)
                SceneLoadManager.Instance.ChangeScene(0, 1, 1, Color.black, "MainMenu").Forget();

            if (SceneLoadManager.Instance == null)
            {
#if UNITY_EDITOR
                Debug.Log("SceneManager 없음");
#endif
            }
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
