using UnityEngine;
[System.Serializable]
public class LevelConfig {
    public string levelName;
    public int levelNumber;
    [Header("Spawn Points")]
    public Transform[] boardSpawnPoints;
    public Transform[] crateSpawnPoints;

    [Header("Level Rules")]
    public int cratesFillToWin;
    public int totalCardHoldersToSpawn;
}
