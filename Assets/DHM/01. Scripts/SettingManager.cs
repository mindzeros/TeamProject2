using Cysharp.Threading.Tasks;
using KDH.Scripts.Systems;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingPanel;

    [SerializeField] private bool canESC;

    private void Update()
    {
        if (!canESC)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ActiveSettingUI();
        }
    }

    public void OnClickMainButton()
    {
        SceneLoadManager.Instance.ChangeScene(0, 1, 0, Color.black, "MainMenu").Forget();
    }

    public void ActiveSettingUI()
    {
        if (settingPanel != null)
            settingPanel.SetActive(!settingPanel.activeSelf);
    }
}
