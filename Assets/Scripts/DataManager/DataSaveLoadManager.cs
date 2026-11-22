using System.IO;
using UnityEngine;

public static class DataSaveLoadManager
{
    public static PlayerProgressData playerProgressData;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "playerProgress.json");

    public static PlayerProgressData GetData()
    {
        if (playerProgressData == null)
        {
            playerProgressData = LoadGame();

            if (playerProgressData == null)
            {
                playerProgressData = new PlayerProgressData();
                SaveGame(playerProgressData);
            }
        }

        return playerProgressData;
    }

    public static void SaveGame(PlayerProgressData data)
    {
        if (data == null) return;

        playerProgressData = data;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    public static PlayerProgressData LoadGame()
    {
        if (!File.Exists(SavePath))
            return null;

        string json = File.ReadAllText(SavePath);
        if (string.IsNullOrEmpty(json))
            return null;

        playerProgressData = JsonUtility.FromJson<PlayerProgressData>(json);
        return playerProgressData;
    }
}