using TMPro;
using UnityEngine;

public class CoinsUi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;

    void Start()
    {
        UpdateCoinUi();
    }

    void UpdateCoinUi()
    {
        var data = DataSaveLoadManager.playerProgressData ?? DataSaveLoadManager.LoadGame();
        if(data == null)
        {
            Debug.Log("Data is null in coins ui");
            return;
        }
        if(coinText != null)
        {
            coinText.text = data.totalCoins.ToString();
        }
    }
}
