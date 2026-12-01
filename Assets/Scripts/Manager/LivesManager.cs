using System;
using UnityEngine;
using TMPro;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance { get; private set; }

    [Header("Settings")]
    private int maxLives = 5;
    [SerializeField] private int regenMinutes = 20;

    [Header("Data")]
    [SerializeField] private PlayerProgressDataObject playerData;

    [Header("Optional UI (Main Menu / HUD)")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text timerText;

    private int currentLives;
    public int CurrentLives => currentLives;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        SyncFromSave();
    }

    private void Start()
    {
        SyncFromSave();
    }

    private void Update()
    {
        UpdateRegenTimer();
    }
    public bool CanPlay()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();
        currentLives = Mathf.Clamp(data.currentLives, 0, maxLives);
        return currentLives > 0;
    }
    public void SyncFromSave()
    {
        PlayerProgressData data = DataSaveLoadManager.LoadGame() ?? DataSaveLoadManager.GetData();

        if (playerData != null)
            playerData.playerProgressData = data;

        currentLives = Mathf.Clamp(data.currentLives, 0, maxLives);
        ProcessOfflineRegen(data);
        UpdateLivesUI();
    }
    public bool TryRefillLives(int cost)
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();
        if(data.totalCoins < cost)
        {
            return false;
        }
        data.totalCoins -= cost;
        data.currentLevel = maxLives;
        data.nextLifeTime = "";
        currentLives = maxLives;
        if(playerData != null)
        {
            playerData.playerProgressData = data;
        }
        DataSaveLoadManager.SaveGame(data);
        UpdateLivesUI();
        return true;
    }
    public void DeductLives()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();

        if (data.currentLives <= 0) return;

        data.currentLives = Mathf.Max(0, data.currentLives - 1);
        currentLives = data.currentLives;

        if (data.currentLives < maxLives && string.IsNullOrEmpty(data.nextLifeTime))
        {
            data.nextLifeTime = DateTime.Now.AddMinutes(regenMinutes).ToString("o");
        }

        if (playerData != null)
            playerData.playerProgressData = data;

        DataSaveLoadManager.SaveGame(data);
        UpdateLivesUI();
    }

    private void ProcessOfflineRegen(PlayerProgressData data)
    {
        if (data.currentLives >= maxLives)
        {
            if (!string.IsNullOrEmpty(data.nextLifeTime))
            {
                data.nextLifeTime = "";
                DataSaveLoadManager.SaveGame(data);
            }
            return;
        }

        if (string.IsNullOrEmpty(data.nextLifeTime))
        {
            data.nextLifeTime = DateTime.Now.AddMinutes(regenMinutes).ToString("o");
            DataSaveLoadManager.SaveGame(data);
            return;
        }

        if (!DateTime.TryParse(data.nextLifeTime, out DateTime nextLife))
            return;

        bool changed = false;

        while (data.currentLives < maxLives && DateTime.Now >= nextLife)
        {
            data.currentLives++;
            nextLife = nextLife.AddMinutes(regenMinutes);
            changed = true;
        }

        if (data.currentLives >= maxLives)
        {
            data.currentLives = maxLives;
            data.nextLifeTime = "";
            changed = true;
        }
        else if (changed)
        {
            data.nextLifeTime = nextLife.ToString("o");
        }

        if (changed)
        {
            currentLives = data.currentLives;
            if (playerData != null)
                playerData.playerProgressData = data;

            DataSaveLoadManager.SaveGame(data);
        }
    }

    private void UpdateRegenTimer()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();

        if (data.currentLives >= maxLives)
        {
            if (timerText != null) timerText.text = "FULL";
            return;
        }

        if (string.IsNullOrEmpty(data.nextLifeTime))
            return;

        if (!DateTime.TryParse(data.nextLifeTime, out DateTime nextLife))
            return;

        TimeSpan remaining = nextLife - DateTime.Now;

        if (remaining.TotalSeconds <= 0)
        {
            ProcessOfflineRegen(data);
            UpdateLivesUI();
            return;
        }

        if (timerText != null)
        {
            timerText.text = $"{remaining.Minutes:00}:{remaining.Seconds:00}";
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = currentLives.ToString();

        if (timerText != null && currentLives >= maxLives)
            timerText.text = "FULL";
    }
}