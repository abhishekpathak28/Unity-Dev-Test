using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButtonManager : MonoBehaviour
{
   public void OnPlayButtonClick()
    {
        if (!LivesManager.Instance.CanPlay())
        {
            Debug.Log("Player Has No Lives Can not Play");
            return;
        }
        var data = DataSaveLoadManager.playerProgressData ?? DataSaveLoadManager.LoadGame();
        if(data == null)
        {
            Debug.LogError("No Saved data availabe in PlayButton Manager");
            return;
        }
        int currentLevel = data.currentLevel;
        int sceneNumber = ((currentLevel - 1) / 5) +1;
        string sceneToLoad = "Scene "+sceneNumber;
        Debug.Log(" Player is on Level " + currentLevel + ". Loading Scene" + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);


    }    
}
