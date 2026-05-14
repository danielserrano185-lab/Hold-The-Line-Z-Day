using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject settingsMenu;
    public void StartGame()
    {
        SceneManager.LoadScene("Lvl_1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GoToSettings()
    {
        if (settingsMenu != null)
            settingsMenu.SetActive(true);
    }

    public void BackFromSettings()
    {
        if (settingsMenu != null)
            settingsMenu.SetActive(false);
    }
}
