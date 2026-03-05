using UnityEngine;

public class SplineSpwanManager : MonoBehaviour
{
   [SerializeField] private PlayerProgressDataObject playerData;
   [SerializeField] private GameObject[] splines;
   [SerializeField] private Transform splineSpwanPoint;
    void Awake()
    {
        PlayerProgressData savedData = DataSaveLoadManager.LoadGame();
        if (savedData != null)
        {
            playerData.playerProgressData = savedData;
            // Debug.Log("Successfully loaded JSON data. Real Level is: " + savedData.currentLevel);
        }
        else
        {
            Debug.Log("No save file found. Using default Level 1.");
        }
        if(playerData != null && splines.Length>0)
        {
            int currentLevel = playerData.playerProgressData.currentLevel;
            // Debug.Log("Current level " + currentLevel);
            int calculatedIndex = (currentLevel - 1) / 5;
            int safeIndex = Mathf.Min(calculatedIndex, splines.Length - 1); 

            Instantiate(splines[safeIndex],splineSpwanPoint.position,splineSpwanPoint.rotation,splineSpwanPoint);
            Debug.Log("Spawning Spline Index: " + safeIndex + " for Level: " + currentLevel);
        }
        else
        {
            Debug.Log("Players data is null in SplineSpwan Manager ");
        }
    }
}
