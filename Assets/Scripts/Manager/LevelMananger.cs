using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    [Header("Level Selection")]
    [SerializeField] private LevelData[] levels;
    [SerializeField] private int firstLevelNumber = 11;
    [SerializeField] private bool loadSavedLevel = true;

    public LevelData CurrentLevel { get; private set; }
    public int CurrentLevelIndex { get; private set; }
    public int CratesFilled { get; private set; }
    public bool IsPlaying { get;  set; }
    private int cratedSequenceIndex;
    private int replacementSequenceIndex;
    private const string ProgressKey = "CardColor_LastUnlockedLevel";
    [SerializeField] private PlayerProgressDataObject playerData;

    [Header("Level UI")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private float sliderAnimDuration = 0.25f;
    private void Awake()
    {
        if(Instance !=null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void InitializeGame()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("LevelManager: No LevelData assets assigned");
            return;
        }

        int savedLevel = playerData.playerProgressData.currentLevel;

        int requestedLevel = loadSavedLevel
            ? Mathf.Max(savedLevel, firstLevelNumber)
            : firstLevelNumber;

        LoadLevelNumber(requestedLevel);
    }

    public void LoadLevelNumber(int levelNumber)
    {
        int index = levelNumber - firstLevelNumber;

        if (index < 0 || index >= levels.Length)
        {
            Debug.LogWarning(
                $"Level {levelNumber} is not configured in LevelManager."
            );
            return;
        }

        if (levels[index] == null)
        {
            Debug.LogError($"LevelData at index {index} is NULL!");
            return;
        }

        CurrentLevelIndex = index;
        CurrentLevel = levels[index];

        CratesFilled = 0;
        cratedSequenceIndex = 0;
        replacementSequenceIndex = 0;

        UpdateLevelUI(true);

        IsPlaying = true;

        playerData.playerProgressData.currentLevel = Mathf.Max(
          playerData.playerProgressData.currentLevel,
          levelNumber
      );
        DataSaveLoadManager.SaveGame(playerData.playerProgressData);

        if (GameManager.Instance != null)
        {
            Debug.Log($"LevelManager: Building Level {levelNumber}");

            GameManager.Instance.BuildLevel(CurrentLevel);
        }
        else
        {
            Debug.LogError("LevelManager: GameManager.Instance is missing!");
        }
    }

    public CardColor GetNextCrateColor()
    {
        if (CurrentLevel == null)
            return (CardColor)Random.Range(0, 4);

        CardColor color = CurrentLevel.GetCrateColor(cratedSequenceIndex);
        cratedSequenceIndex++;
        return color;
    }
    public CardHolderLevelConfig GetNextReplacementConfig()
    {
        if (CurrentLevel == null) return new CardHolderLevelConfig();
        CardHolderLevelConfig config = CurrentLevel.GetRepalcementConfig(replacementSequenceIndex);
        replacementSequenceIndex++;
        return config;
    }
    public void RegisterCrateFilled()
    {
        if (!IsPlaying || CurrentLevel == null)
            return;

        CratesFilled++;
        UpdateLevelUI(false);
        Debug.Log($"Crates filled: {CratesFilled}/{CurrentLevel.cratesFillToWin}");

        if (CratesFilled >= CurrentLevel.cratesFillToWin)
        {
            IsPlaying = false;
            if (LevelResultManager.Instance != null)
                LevelResultManager.Instance.ShowWin();
        }
    }
    public void RegisterConveyorOverflow()
    {
        if (!IsPlaying)
            return;

        IsPlaying = false;

        if (OutOfSpaceUI.Instance != null)
            OutOfSpaceUI.Instance.OnConveyorFull();
        else if (LevelResultManager.Instance != null)
            LevelResultManager.Instance.ShowLose();
    }
    public void LoadNextLevel()
    {
        int nextNumber = CurrentLevel.levelNumber + 1;
        LoadLevelNumber(nextNumber);
        if (OutOfSpaceUI.Instance != null)
            OutOfSpaceUI.Instance.ResetForNewLevel();
    }

    public void ReloadCurrentLevel()
    {
        if (CurrentLevel != null)
            LoadLevelNumber(CurrentLevel.levelNumber);
    }

    public void StopGameplay()
    {
        IsPlaying = false;
    }
    private void UpdateLevelUI(bool instant)
    {
        if (CurrentLevel == null) return;

        if (levelText != null)
            levelText.text = $"Level {CurrentLevel.levelNumber}";

        if (progressSlider != null)
        {
            progressSlider.minValue = 0;
            progressSlider.maxValue = CurrentLevel.cratesFillToWin;

            progressSlider.DOKill();
            if (instant)
                progressSlider.value = CratesFilled;
            else
                progressSlider.DOValue(CratesFilled, sliderAnimDuration).SetEase(Ease.OutQuad);
        }
    }

}
