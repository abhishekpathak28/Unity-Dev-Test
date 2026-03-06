using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI timerText;
    [Header("Settings")]
    public int maxLives = 5;
    public int regainTimer=20;
    public int afkPenaltyMinutes = 5;
    public int gameplaySceneIndex = 1;

    int currentLives;
    DateTime nextLifeTime;
    DateTime pauseStartTimer;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        LoadLives();
    }

    void Update()
    {
        if (currentLives < maxLives)
        {
            TimeSpan timeRemaining = nextLifeTime -DateTime.Now;
            if(timeRemaining.TotalSeconds <= 0)
            {
                currentLives ++;
                if(currentLives < maxLives)
                {
                    nextLifeTime = nextLifeTime.AddMinutes(regainTimer);


                }
                SaveLivesData();
                UpdateUI();
            }
            else
            {
                timerText.text = string.Format("{0:D2}:{1:D2}", timeRemaining.Minutes, timeRemaining.Seconds);
            }
        }
    }
    public void LoadLives()
    {
        var data = DataSaveLoadManager.playerProgressData ?? DataSaveLoadManager.LoadGame();
        if(data == null)
        {
            Debug.Log("Data is null in Lives Manager");
            return;
        }
        currentLives = data.currentLives;
        if (string.IsNullOrEmpty(data.nextLifeTime))
        {
            currentLives=maxLives;
            SaveLivesData();
        }
        else
        {
            nextLifeTime = DateTime.Parse(data.nextLifeTime);
            if (currentLives < maxLives)
            {
                TimeSpan timePassed = DateTime.Now - nextLifeTime;
                if (timePassed.TotalSeconds >= 0)
                {
                    int lifeToAdd = 1+ (int)(timePassed.TotalMinutes/regainTimer);
                    currentLives += lifeToAdd;
                    if(currentLives > maxLives)
                    {
                        currentLives = maxLives;
                    }
                    else
                    {
                        nextLifeTime = nextLifeTime.AddMinutes(lifeToAdd * regainTimer);
                    }
                    SaveLivesData();
                    // UpdateUI();
                }
                // else
                // {
                //     double remainingTime = timePassed.TotalMinutes % regainTimer;
                //     nextLifeTime = DateTime.Now.AddMinutes(regainTimer - remainingTime);
                // }
            }
        }
        UpdateUI();
    }
    public void SaveLivesData()
    {
        var data = DataSaveLoadManager.playerProgressData;
        if(data !=null)
        {
            data.currentLives = currentLives;
            data.nextLifeTime = (currentLives < maxLives)?nextLifeTime.ToString():"";
            DataSaveLoadManager.SaveGame(data);
        }
        UpdateUI();
    }
    public void UpdateUI()
    {
        if(livesText !=null ) livesText.text = currentLives.ToString();
        if(currentLives >=maxLives && timerText != null)
        {
            timerText.text = "MAX";
        }

    }
    public void DeductLives()
    {
        if(currentLives > 0)
        {
            currentLives --;
            if(currentLives == maxLives - 1)
            {
                nextLifeTime = DateTime.Now.AddMinutes(regainTimer);
            }
            SaveLivesData();
        }
    }
    public bool CanPlay()
    {
        return currentLives > 0;
    }
    void OnApplicationPause(bool IsPaused)
    {
        if (IsPaused)
        {
            pauseStartTimer = DateTime.Now;
            SaveLivesData();
        }
        else
        {
            TimeSpan timeAway = DateTime.Now - pauseStartTimer;
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            if (currentScene == gameplaySceneIndex && timeAway.TotalMinutes >= afkPenaltyMinutes)
            {
                Debug.Log("Player minimized the game for too long. Penalty applied!");
                DeductLives();
                SceneManager.LoadScene(0);
            }
            else
            {
                LoadLives();
            }
        }
    }
}
