using UnityEngine;
using System.Collections;

public class LevelIntro : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject storyPanel;

    [Header("Story Settings")]
    public float autoCloseTimer = 60f;
    public float minReadTime = 3f;

    private bool isReadingStory = false;
    private bool canSkip = false;

    void Start()
    {
        ShowStory();
    }

    void Update()
    {
        if (isReadingStory && canSkip && Input.GetButtonDown("Fire1"))
        {
            CloseStory();
        }
    }

    public void ShowStory()
    {
        isReadingStory = true;
        canSkip = false;

        Time.timeScale = 0f;

        if (storyPanel != null) storyPanel.SetActive(true);

        StartCoroutine(UnlockSkipRoutine());
        StartCoroutine(AutoCloseRoutine());
    }

    private IEnumerator UnlockSkipRoutine()
    {
        yield return new WaitForSecondsRealtime(minReadTime);
        canSkip = true;
    }

    private IEnumerator AutoCloseRoutine()
    {
        yield return new WaitForSecondsRealtime(autoCloseTimer);

        if (isReadingStory)
        {
            CloseStory();
        }
    }

    private void CloseStory()
    {
        isReadingStory = false;

        if (storyPanel != null) storyPanel.SetActive(false);

        Time.timeScale = 1f;

        if (GameManager.instance != null)
        {
            GameManager.instance.StartLevelLogic();
        }
    }
}