using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public GameObject pauseMenu;
    public GameObject settingsMenu;

    [Header("Game State")]
    public bool isPaused = false;
    private int currentScore = 0;
    private int currentLevel = 1;
    private GunsManager weaponManager;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenu != null)
            {
                if (isPaused) ResumeGame();
                else PauseGame();
            }
        }

        if (weaponManager != null)
        {
            weaponManager.CheckScoreUnlocks(currentScore);
            weaponManager.CheckLevelUnlocks(currentLevel);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isPaused = false;
        Time.timeScale = 1f;

        FindSceneReferences();
        UpdateScoreDisplay();

    }

    public void StartLevelLogic()
    {
        if (EnemiesManager.instance != null)
        {
            EnemiesManager.instance.SetLevel(currentLevel);
        }
    }

    private void FindSceneReferences()
    {
        GameObject foundScoreTextObject = GameObject.Find("ScoreBoard");
        if (foundScoreTextObject != null)
            scoreText = foundScoreTextObject.GetComponent<TextMeshProUGUI>();

        weaponManager = FindFirstObjectByType<GunsManager>();

        pauseMenu = GameObject.Find("PauseMenu");
        if (pauseMenu != null) pauseMenu.SetActive(false);

        settingsMenu = GameObject.Find("SettingsMenu");
        if (settingsMenu != null) settingsMenu.SetActive(false);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore;
    }

    public int GetScore()
    {
        return currentScore;
    }

    public void OnLevelComplete()
    {
        StartCoroutine(LevelTransitionRoutine());
    }

    private IEnumerator LevelTransitionRoutine()
    {
        yield return new WaitForSeconds(2.0f);
        currentLevel++;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pauseMenu != null) pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        if (EnemiesManager.instance != null) Destroy(EnemiesManager.instance.gameObject);
        Destroy(gameObject);
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToSettings()
    {
        if (settingsMenu != null) settingsMenu.SetActive(true);
    }

    public void BackFromSettings()
    {
        if (settingsMenu != null) settingsMenu.SetActive(false);
    }
}
