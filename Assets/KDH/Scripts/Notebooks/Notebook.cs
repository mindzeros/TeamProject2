using KDH.Scripts.Cameras;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KDH.Scripts.Notebooks
{
    public class Notebook : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public GameObject MonitorScreen { get; private set; }
        [SerializeField] private CameraZoom cameraZoom;
        [SerializeField] private RoomViewController roomController;

        public bool IsActive => MonitorScreen.activeSelf;
        private bool _isRunning;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal bool IsTransitioning => _isRunning;
#endif

        private void Start()
        {
            if (IsActive)
            {
                MonitorScreen.SetActive(false);
            }
        }

        public async void HandleChangeActive() // 버튼과 직렬화로 연결 됌
        {
            if (_isRunning || GameManager.Instance?.OpeningTutorial?.CanToggleNotebook(this) == false)
            {
                return;
            }

            try
            {
                _isRunning = true;

                if (MonitorScreen.activeSelf)
                {
                    MonitorScreen.SetActive(false);
                    await cameraZoom.CameraZoomOut();
                    roomController.Arrows.SetActive(true);
                }
                else
                {
                    roomController.Arrows.SetActive(false);
                    await cameraZoom.CameraZoomIn();
                    MonitorScreen.SetActive(true);
                }
            }
            catch ( Exception exception)
            {
                Debug.Log(exception);
            }
            finally
            {
                _isRunning = false;
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            
        }
    }
}
