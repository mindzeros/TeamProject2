using UnityEngine;
using UnityEngine.SceneManagement;

namespace KDH.Scripts.Systems
{
    public class TestSceneManager : MonoBehaviour
    {
        public void LoadInGameScene()
        {
            SceneManager.LoadScene("InGame");
        }
    }
}
