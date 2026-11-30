using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using Unity.Cinemachine;
using UnityEngine;

namespace KDH.Scripts.Cameras
{
    public class CameraZoom : MonoBehaviour
    {
        [Header("Start Values")]
        [SerializeField] private float zoomInValue;
        [SerializeField] private Vector3 startPosition;
        [Header("End Values")]
        [SerializeField] private float zoomOutValue;
        [SerializeField] private Vector3 endPosition;
        [SerializeField] private CinemachineCamera _camera;
        [SerializeField] private float duration;

        private bool _isRunning;
        public bool IsRunning => _isRunning;
        private bool _zooming;
        public bool Zooming => _zooming;

        public async UniTask CameraZoomIn()
        {
            if (_isRunning)
            {
                return;
            }

            _isRunning = true;
            _zooming = true;

            try
            {
                Sequence seq = DOTween.Sequence();
                _ = seq.Append(DOTween.To(() => _camera.Lens.OrthographicSize, x => _camera.Lens.OrthographicSize = x,zoomInValue,duration).SetEase(Ease.InOutCubic));
                _ = seq.Join(_camera.transform.DOMove(endPosition, duration).SetEase(Ease.InOutCubic));

                await seq.AsyncWaitForCompletion();
            }
            catch (Exception exception)
            {
                Debug.Log(exception);
            }
            finally
            {
                _isRunning = false;
            }
        }

        public async UniTask CameraZoomOut()
        {
            if (_isRunning)
            {
                return;
            }

            _isRunning = true;
            _zooming = false;

            try
            {
                Sequence seq = DOTween.Sequence();
                _ = seq.Append(DOTween.To(() => _camera.Lens.OrthographicSize, x => _camera.Lens.OrthographicSize = x, zoomOutValue, duration).SetEase(Ease.InOutCubic));
                _ = seq.Join(_camera.transform.DOMove(startPosition, duration).SetEase(Ease.InOutCubic));

                await seq.AsyncWaitForCompletion();
            }
            catch (Exception exception)
            {
                Debug.Log(exception);
            }
            finally
            {
                _isRunning = false;
            }
        }
    }
}
