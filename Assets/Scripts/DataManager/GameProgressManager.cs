using UnityEngine;

public class GameProgressManager : MonoBehaviour
{

    [SerializeField] private PlayerProgressDataObject playerData;
    public static GameProgressManager Instance;
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
            Instance =this;
            DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        if(playerData == null)
        {
            Debug.Log("Players data is null in GameProgress Manager ");
            return;
        }
        InitProgress();
    }
    void InitProgress()
    {
        //  Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
         var data = DataSaveLoadManager.LoadGame();
         if(data == null)
        {
            Debug.Log("No existing save found. Creating default data...");
            PlayerProgressData ppd = new ("Guest",0,1,50,5,"20");
            DataSaveLoadManager.playerProgressData = ppd;
            DataSaveLoadManager.SaveGame(ppd);
        
        if (DataSaveLoadManager.playerProgressData == null) {
                Debug.LogError("InitProgress FAILED: playerProgressData is still null!");
        }
        }
              else {
            // Debug.Log("Loaded saved progress" + DataSaveLoadManager.LoadGame().playerName);
            // Debug.Log("InitProgress SUCCESS: Player = " +
            // DataSaveLoadManager.playerProgressData.playerName +
            // " | Coins = " + DataSaveLoadManager.playerProgressData.totalCoins + " " + DataSaveLoadManager.playerProgressData.currentLevel.ToString());
        }
    }

}
