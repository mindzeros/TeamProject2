using KDH.Scripts.Cameras;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Yarn.Unity;

namespace KDH.Scripts.Notebooks
{
    public class Notebook : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public GameObject MonitorScreen { get; private set; }
        [SerializeField] private CameraZoom cameraZoom;
        [SerializeField] private RoomViewController roomController;

        public bool IsActive => MonitorScreen.activeSelf;
        private bool _isRunning;
        private DialogueRunner dialogueRunner;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal bool IsTransitioning => _isRunning;
#endif

        private void Start()
        {
            if (IsActive)
            {
                MonitorScreen.SetActive(false);
            }

            dialogueRunner = GameManager.Instance?.DialogueRunner;
            if (dialogueRunner != null)
                dialogueRunner.onDialogueComplete?.AddListener(KeepRoomArrowsHidden);
        }

        private void OnDestroy()
        {
            if (dialogueRunner != null)
                dialogueRunner.onDialogueComplete?.RemoveListener(KeepRoomArrowsHidden);

            if (roomController != null)
                roomController.NotebookBlocksMovement = false;
        }

        private void KeepRoomArrowsHidden()
        {
            if (_isRunning || IsActive)
                roomController.Arrows.SetActive(false);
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
                roomController.NotebookBlocksMovement = true;
                roomController.RefreshArrows();

                if (MonitorScreen.activeSelf)
                {
                    MonitorScreen.SetActive(false);
                    await cameraZoom.CameraZoomOut();
                }
                else
                {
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
                if (this != null && roomController != null)
                {
                    roomController.NotebookBlocksMovement = IsActive;
                    if (dialogueRunner == null || !dialogueRunner.IsDialogueRunning)
                        roomController.RefreshArrows();
                }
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
