using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class LevelResultManager : MonoBehaviour
{
    public static LevelResultManager Instance { get; private set; }

    [Header("Result UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private LosePanelUI losePanelUI;

    [Header("Coins")]
    [SerializeField] private int coinsPerWin = 10;
    [SerializeField] private TMP_Text totalCoinsText;
    [SerializeField] private TMP_Text winRewardCoinsText;
    [SerializeField] private PlayerProgressDataObject playerData;

    [Header("Mystery Unlock Progress")]
   // [SerializeField] private MysteryUnlockProgressUI mysteryUnlockUI;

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

    private void Start()
    {
        RefreshCoinUIInstant();
    }

    public void ShowWin()
    {
        if (resultShown) return;
        resultShown = true;

        if (winPanel != null) winPanel.SetActive(true);

        AwardWinCoins();

      //  if (mysteryUnlockUI != null && LevelManager.Instance != null && LevelManager.Instance.CurrentLevel != null)
      //      mysteryUnlockUI.ShowProgress(LevelManager.Instance.CurrentLevel.levelNumber);

        Debug.Log("LEVEL WON!");
    }

    public void ShowLose(Action onAnimComplete = null)
    {
        if (resultShown) return;
        resultShown = true;

        PlayerProgressData data = DataSaveLoadManager.GetData();
        int livesBefore = data.currentLives;

        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.DeductLives();
        }
        else if (data.currentLives > 0)
        {
            data.currentLives--;
            if (data.currentLives < 5 && string.IsNullOrEmpty(data.nextLifeTime))
                data.nextLifeTime = DateTime.Now.AddMinutes(20).ToString("o");

            if (playerData != null)
                playerData.playerProgressData = data;

            DataSaveLoadManager.SaveGame(data);
        }

        int livesAfter = data.currentLives;

        if (losePanelUI != null)
            losePanelUI.PlayLoseAnimation(livesBefore, livesAfter);
        else if (losePanel != null)
            losePanel.SetActive(true);

        Debug.Log("LEVEL LOST!");
    }

    private void AwardWinCoins()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();

        int oldCoins = data.totalCoins;
        int newCoins = oldCoins + coinsPerWin;
        data.totalCoins = newCoins;

        if (playerData != null)
            playerData.playerProgressData = data;

        DataSaveLoadManager.SaveGame(data);

        if (winRewardCoinsText != null)
            winRewardCoinsText.text = coinsPerWin.ToString();

        if (totalCoinsText != null)
        {
            int displayedCoins = oldCoins;
            DOTween.To(() => displayedCoins, x =>
            {
                displayedCoins = x;
                totalCoinsText.text = displayedCoins.ToString("N0");
            }, newCoins, 0.6f).SetEase(Ease.OutQuad);
        }
    }

    public void RefreshCoinUIInstant()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();

        if (playerData != null)
            playerData.playerProgressData = data;

        if (totalCoinsText != null)
            totalCoinsText.text = data.totalCoins.ToString("N0");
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
        if (DataSaveLoadManager.GetData().currentLives <= 0)
            return;
        if (isLoading) return;

        resultShown = false;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        if (LevelManager.Instance != null)
            StartCoroutine(LoadLevelWithScreen(() => LevelManager.Instance.ReloadCurrentLevel()));
    }

    private IEnumerator LoadLevelWithScreen(Action loadAction)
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