using TMPro;
using UnityEngine;

public class LevelIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI previousLevelText;
    [SerializeField] private TextMeshProUGUI currentLevelText;
    [SerializeField] private TextMeshProUGUI nextLevelText;
    void Start()
    {
        UpdateUi();
    }
    void UpdateUi()
    {
        var data = DataSaveLoadManager.playerProgressData;
        if(data == null)
        {
            Debug.LogWarning("No save data found in LevelIndicator Waiting for save creation.");
            return;
        }
        int maxLevel = data.totalLevels;
        Debug.Log("Current level is " + data.currentLevel);
        // int currentLevel = Mathf.Clamp(data.currentLevel, 1, maxLevel);
        int currentLevel = data.currentLevel;
        Debug.Log("Current leve is " + currentLevel);
        int previousLevel = currentLevel - 1;
        Debug.Log("previous level is " + previousLevel);
        int nextLevel = currentLevel + 1;
        Debug.Log("Next Level is " + nextLevel);

        currentLevelText.text = currentLevel.ToString();
        if (previousLevel < 1)
        {
            previousLevelText.gameObject.SetActive(false);
        }
        else
        {
            previousLevelText.gameObject.SetActive(true);
            previousLevelText.text = previousLevel.ToString();
        }

        if (nextLevel > maxLevel)
        {
            nextLevelText.gameObject.SetActive(false);
            Debug.Log("Next Level is more than max" + nextLevel);

        }
        else
        {
            nextLevelText.gameObject.SetActive(true);
            nextLevelText.text = nextLevel.ToString();
        }
    }
}
