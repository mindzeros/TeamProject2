using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingPanel;

    public void OnClickMainButton()
    {
        SceneManager.LoadScene(0);
    }

    public void OnClickOpenSetting()
    {
        if (settingPanel != null)
            settingPanel.SetActive(true);
    }

    public void OnClickCloseSetting()
    {
        if (settingPanel != null)
            settingPanel.SetActive(false);
    }
}
