
using UnityEngine;

public class PlayButtonManager : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private string tutorialLevelScene;
    [SerializeField] private string mainLevelScene;

    public void OnPlayButtonClick()
    {
        if (!LivesManager.Instance.CanPlay())
        {
            Debug.Log("Player has no lives. Cannot play.");
            return;
        }

        var data = DataSaveLoadManager.playerProgressData
                   ?? DataSaveLoadManager.LoadGame();

        if (data == null)
        {
            Debug.LogError("No saved data available in PlayButtonManager!");
            return;
        }

        int currentLevel = data.currentLevel;

        string sceneToLoad;

        if (currentLevel >= 1 && currentLevel <= 10)
        {
            sceneToLoad = tutorialLevelScene;
        }
        else
        {
            sceneToLoad = mainLevelScene;
        }

        Debug.Log($"Player is on Level {currentLevel}. Loading {sceneToLoad}");

        LoadingPanel.Instance.Load(sceneToLoad);
    }
}
