using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KDH.Scripts.Systems
{
    public class SceneLoadManager : MonoBehaviour
    {
        public static SceneLoadManager Instance;
        [SerializeField] private Image targetRect;
        [SerializeField] private TextMeshProUGUI deadMessage;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                DontDestroyOnLoad(targetRect.gameObject.transform.root.gameObject);
            }
            else
            {
                Destroy(gameObject);
                Destroy(targetRect.gameObject.transform.root.gameObject);
                return;
            }
        }

        public async UniTask ChangeScene(float fadeTime, float relateTime, Color backgroundColor, string sceneName, string deadMesage = null)
        {
            await UniTask.WaitForSeconds(3.5f);

            Sequence seq = DOTween.Sequence();

            targetRect.color = new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, 0);
            targetRect.gameObject.SetActive(true);

            if (deadMesage != null)
            {
                deadMessage.gameObject.SetActive(true);
                deadMessage.color = new Color(255, 255, 255, 0);
                deadMessage.SetText(deadMesage);
                _ = seq.Append(targetRect.DOFade(1, fadeTime));
                _ = seq.Join(deadMessage.DOFade(1, fadeTime));
                _ = seq.AppendInterval(relateTime);
                _ = seq.AppendCallback(() => SceneManager.LoadScene(sceneName));
                _ = seq.Append(targetRect.DOFade(0, fadeTime));
                _ = seq.Join(deadMessage.DOFade(0, fadeTime));
                _ = seq.AppendCallback(() => targetRect.gameObject.SetActive(false));
                _ = seq.AppendCallback(() => deadMessage.gameObject.SetActive(false));
                return;
            }

            _ = seq.Append(targetRect.DOFade(1, fadeTime));
            _ = seq.AppendInterval(relateTime);
            _ = seq.AppendCallback(() => SceneManager.LoadScene(sceneName));
            _ = seq.Append(targetRect.DOFade(0, fadeTime));
            _ = seq.AppendCallback(() => targetRect.gameObject.SetActive(false));
        }
    }
}
