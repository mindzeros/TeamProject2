using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingPanel;

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ActiveSettingUI();
        }
    }

    public void OnClickMainButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ActiveSettingUI()
    {
        if (settingPanel != null)
            settingPanel.SetActive(!settingPanel.activeSelf);
    }
}
