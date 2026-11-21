using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelResultManager : MonoBehaviour
{
    public static LevelResultManager Instance { get; private set; }

    [Header("Result UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Level Transition")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private float loadingDuration = 1.0f;
    [SerializeField] private int maxPlayableLevel = 20;
    [SerializeField] private int mainMenuSceneIndex = 0;

    private bool resultShown;
    private bool isLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (loadingScreen != null) loadingScreen.SetActive(false);
    }

    public void ShowWin()
    {
        if (resultShown) return;
        resultShown = true;
        if (winPanel != null) winPanel.SetActive(true);
        Debug.Log("LEVEL WON!");
    }

    public void ShowLose()
    {
        if (resultShown) return;
        resultShown = true;
        if (losePanel != null) losePanel.SetActive(true);
        Debug.Log("LEVEL LOST!");
    }

    public void NextLevel()
    {
        if (isLoading) return;

        resultShown = false;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevel == null)
            return;

        int currentLevel = LevelManager.Instance.CurrentLevel.levelNumber;

        if (currentLevel >= maxPlayableLevel)
        {
            SceneManager.LoadScene(mainMenuSceneIndex);
            return;
        }

        StartCoroutine(LoadLevelWithScreen(() => LevelManager.Instance.LoadNextLevel()));
    }

    public void RetryLevel()
    {
        if (isLoading) return;

        resultShown = false;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (LevelManager.Instance != null)
            StartCoroutine(LoadLevelWithScreen(() => LevelManager.Instance.ReloadCurrentLevel()));
    }

    private IEnumerator LoadLevelWithScreen(System.Action loadAction)
    {
        isLoading = true;

        if (loadingScreen != null)
            loadingScreen.SetActive(true);

        yield return new WaitForSeconds(0.15f);

        loadAction?.Invoke();

        float remainingTime = Mathf.Max(0f, loadingDuration - 0.15f);
        if (remainingTime > 0f)
            yield return new WaitForSeconds(remainingTime);

        if (loadingScreen != null)
            loadingScreen.SetActive(false);

        isLoading = false;
    }

    public void ReturnToMenu(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}