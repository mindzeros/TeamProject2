using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace KDH.Scripts.UIs
{
    public class NextDayFadeInOutUI : FadeInOutUI
    {
        [SerializeField] private RoomViewController roomViewController;
        [SerializeField] private TextMeshProUGUI _message;
        [field: SerializeField] public TextMeshProUGUI DayText { get; private set; }

        internal void SetDayLabel(string value) => DayText.SetText(value);

        public override void Fade(float fadeInTime, float fadeOutTime, float relateTime, Color backgroundColor)
        {

        }

        public void Fade(float fadeInTime, float fadeOutTime, float relateTime, string message, Action action, Color color, Action deadAction = null, Action onFadeComplete = null)
        {
            Sequence seq = DOTween.Sequence();

            roomViewController.Arrows.SetActive(false);

            _targetRect.gameObject.SetActive(true);
            _message.gameObject.SetActive(true);

            _message.SetText(message);
            SetDayLabel(message);
            _message.color = new Color(color.r, color.g, color.b, 0);

            seq.Append(_targetRect.DOFade(1, fadeInTime).SetEase(Ease.Linear));
            seq.Append(_message.DOFade(1, fadeInTime).SetEase(Ease.Linear));

            seq.AppendInterval(relateTime);
            seq.AppendCallback(() => deadAction?.Invoke());
            seq.AppendCallback(() => action());

            seq.Append(_message.DOFade(0, fadeOutTime).SetEase(Ease.Linear));
            seq.Append(_targetRect.DOFade(0, fadeOutTime).SetEase(Ease.Linear));
            seq.AppendCallback(() => _targetRect.gameObject.SetActive(false));
            seq.AppendCallback(() => _message.gameObject.SetActive(false));
            seq.AppendCallback(() =>
            {   
                if (GameManager.Instance.Survey.IsDead && deadAction != null)
                {
                    roomViewController.Arrows.SetActive(false);
                    return;
                }

                roomViewController.Arrows.SetActive(true);
                onFadeComplete?.Invoke();
            });
        }
    }
}