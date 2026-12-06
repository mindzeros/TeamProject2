using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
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

        private bool _isRunning;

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

        public async UniTask ChangeScene(float firstDelay, float fadeTime, float relateTime, Color backgroundColor, string sceneName, string deadMesage = null, Action onEndAction = null)
        {
            if (_isRunning)
            {
                return;
            }

            _isRunning = true;

            await UniTask.WaitForSeconds(firstDelay);

            Sequence seq = DOTween.Sequence();

            targetRect.color = new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, 0);
            targetRect.gameObject.SetActive(true);

            if (deadMesage != null)
            {
                deadMessage.gameObject.SetActive(true);
                deadMessage.color = new Color(255, 255, 255, 0);
                deadMessage.SetText(deadMesage);
                _ = seq.Append(targetRect.DOFade(1, fadeTime));
                _ = seq.Append(deadMessage.DOFade(1, fadeTime));
                _ = seq.AppendInterval(relateTime);
                _ = seq.AppendCallback(() => SceneManager.LoadScene(sceneName));
                _ = seq.AppendCallback(() => onEndAction?.Invoke());
                _ = seq.Append(deadMessage.DOFade(0, fadeTime));
                _ = seq.Append(targetRect.DOFade(0, fadeTime));
                _ = seq.AppendCallback(() => targetRect.gameObject.SetActive(false));
                _ = seq.AppendCallback(() => deadMessage.gameObject.SetActive(false));
                _ = seq.AppendCallback(() => _isRunning = false);
                return;
            }

            _ = seq.Append(targetRect.DOFade(1, fadeTime));
            _ = seq.AppendInterval(relateTime);
            _ = seq.AppendCallback(() => SceneManager.LoadScene(sceneName));
            _ = seq.Append(targetRect.DOFade(0, fadeTime));
            _ = seq.AppendCallback(() => targetRect.gameObject.SetActive(false));
            _ = seq.AppendCallback(() => _isRunning = false);
        }
    }
}
