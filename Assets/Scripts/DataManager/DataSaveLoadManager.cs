using System.IO;
using UnityEngine;

public static class DataSaveLoadManager 
{
    public static PlayerProgressData playerProgressData;
    public static string path = Application.persistentDataPath + "/playersdata.json";
    public static void SaveGame(PlayerProgressData playerDataToSave)
    {
        playerProgressData = playerDataToSave;
        string json = JsonUtility.ToJson(playerProgressData,true);
        File.WriteAllText(path,json);
        playerProgressData = playerDataToSave;

        Debug.Log("Saved JSON: " + json);
        Debug.Log("File saved");
    }
    public static PlayerProgressData LoadGame()
    {
        // Debug.Log(path);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            playerProgressData = JsonUtility.FromJson<PlayerProgressData>(json);
            Debug.Log("Saved JSON: " + json);
            return playerProgressData;
        }
        Debug.Log("Unable to load playaer data");
        return null;
    }
}
