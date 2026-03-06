using UnityEngine;
using System;


[Serializable]
public class PlayerProgressData
{
    public string playerName;
    public int totalCoins;
    public int currentLevel;
    public int totalLevels;
    
    public int currentLives;
    public string nextLifeTime;
    public PlayerProgressData() { }
    public PlayerProgressData(string name,int TotalCoins,int CurrentLevel,int totalLevel,int Lives, string NextLifeTime)
    {
        playerName = name;
        totalCoins = TotalCoins;
        currentLevel = CurrentLevel;
        totalLevels = totalLevel;

        currentLives = Lives;
        nextLifeTime = NextLifeTime;
    }
}

