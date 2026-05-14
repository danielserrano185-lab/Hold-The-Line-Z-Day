using UnityEngine;

public class UIBridge : MonoBehaviour
{
    public void ResumeGameFromUI()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ResumeGame();
        }
    }

    public void GoToMainMenuFromUI()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToMainMenu();
        }
    }
    public void GoToSettingsMenuFromUI()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToSettings();
        }
    }

    public void BackFromSettingsFromUI()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.BackFromSettings();
        }
    }
}