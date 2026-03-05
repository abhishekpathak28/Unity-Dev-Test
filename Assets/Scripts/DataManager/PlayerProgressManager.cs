using UnityEngine;
using System;


[Serializable]
public class PlayerProgressData
{
    public string playerName;
    public int totalCoins;
    public int currentLevel;
    public int totalLevels;

    public PlayerProgressData(string name,int TotalCoins,int CurrentLevel,int totalLevel)
    {
        playerName = name;
        totalCoins = TotalCoins;
        currentLevel = CurrentLevel;
        totalLevels = totalLevel;
    }
}

