using UnityEngine;

public class NoLivesPanelUI : MonoBehaviour
{
    [SerializeField] private GameObject noLivesUiPanel;
    [SerializeField] private int refillCost = 900;

    private void Awake()
    {
        if(noLivesUiPanel != null)
        {
            noLivesUiPanel.SetActive(false);
        }

    }
    public void Show()
    {
        if (noLivesUiPanel != null)
            noLivesUiPanel.SetActive(true);
    }
    public void OnRefilledClicked()
    {
        if (LivesManager.Instance == null)
        {
            Debug.Log("Lives Manager is null");
            return;
        }
        if (LivesManager.Instance.TryRefillLives(refillCost))
        {
            Debug.Log("Lives refilled to 5!");
            if (noLivesUiPanel != null)
                noLivesUiPanel.SetActive(false);
        }
        else
        {
            Debug.Log("Not enough coins to refill lives (need 900).");
        }
    }
    public void OnWatchAdClicked()
    {
        Debug.Log("Watch Ad clicked - Rewarded Ad placeholder.");
    }
    public void OnCloseClicked()
    {
        if (noLivesUiPanel != null)
            noLivesUiPanel.SetActive(false);
    }
}
