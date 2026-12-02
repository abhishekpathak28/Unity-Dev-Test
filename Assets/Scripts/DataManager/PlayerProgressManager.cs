using UnityEngine;
using System;


[Serializable]
public class PlayerProgressData
{
    public string playerName;
    public int totalLevels = 50;
    public int currentLevel = 1;
    public int totalCoins = 0;
    public int currentLives = 5;
    public string nextLifeTime = "";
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

