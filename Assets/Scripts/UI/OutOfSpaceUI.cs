using UnityEngine;
using TMPro;
using DG.Tweening;

public class OutOfSpaceUI : MonoBehaviour
{
    public static OutOfSpaceUI Instance { get; private set; }
    [Header("Quit Button")]
    [SerializeField] private GameObject quitButton;
    [SerializeField] private GameObject freeSpaceButton;

    [Header("Pop Up Screen")]
    [SerializeField] private GameObject outOfSpacePanel;
    [SerializeField] private RectTransform popupCard;
    [SerializeField] private GameObject offerContent;    // Step 1: "Clear conveyor..."
    [SerializeField] private GameObject warningContent; 
    [SerializeField] private TMP_Text costText;

    [Header("Not Enough Coins")]
    [SerializeField] private CanvasGroup notEnoughUI;
    [SerializeField] private float notEnoughVisibleTime = 1.5f;

    [Header("Revive Settings")]
    [SerializeField] private int baseCost = 900;
    [SerializeField] private int extraSlotsPerPurchase = 4;

    private int timesPurchasedThisLevel = 0;
    private bool isWarningStep = false;
    private Sequence notEnoughUiSequence;

    private int CurrentCost => baseCost * (timesPurchasedThisLevel + 1);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void ResetForNewLevel()
    {
        timesPurchasedThisLevel = 0;
        isWarningStep = false;
        if (quitButton != null) quitButton.SetActive(false);
        if (outOfSpacePanel != null) outOfSpacePanel.SetActive(false);
        if (notEnoughUI != null) notEnoughUI.gameObject.SetActive(false);
    }
    public void OnConveyorFull()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.IsPlaying = false;

        if (ConveyorController.Instance != null)
            ConveyorController.Instance.SetPaused(true);

        if (quitButton != null)
            quitButton.SetActive(true);
    }
    public void OnQuitButtonClicked()
    {
        isWarningStep = false;

        if (offerContent != null) offerContent.SetActive(true);
        if (warningContent != null) warningContent.SetActive(false);
        if (costText != null) costText.text = CurrentCost.ToString();
        if (freeSpaceButton != null) freeSpaceButton.SetActive(true);
        if (outOfSpacePanel != null)
            outOfSpacePanel.SetActive(true);

        if (popupCard != null)
        {
            popupCard.DOKill();
            popupCard.localScale = Vector3.zero;
            popupCard.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
    }
    public void OnFreeSpaceClicked()
    {
        PlayerProgressData data = DataSaveLoadManager.GetData();
        int cost = CurrentCost;

        if (data.totalCoins < cost)
        {
            ShowNotEnoughCoins();
            return;
        }

        // Deduct coins & save
        data.totalCoins -= cost;
        DataSaveLoadManager.SaveGame(data);

        if (LevelResultManager.Instance != null)
            LevelResultManager.Instance.RefreshCoinUIInstant();

        timesPurchasedThisLevel++;

        // Close UI
        if (outOfSpacePanel != null) outOfSpacePanel.SetActive(false);
        if (quitButton != null) quitButton.SetActive(false);

        // Permanently add slots for this level & resume
        if (ConveyorController.Instance != null)
        {
            ConveyorController.Instance.AddExtraSlots(extraSlotsPerPurchase);
            ConveyorController.Instance.SetPaused(false);
        }

        if (LevelManager.Instance != null)
            LevelManager.Instance.IsPlaying = true;
    }
    public void OnCloseButtonClicked()
    {
        if (!isWarningStep)
        {
            // First click: switch to "We will lose one life!" warning
            isWarningStep = true;
          //  if (offerContent != null) offerContent.SetActive(false);
            if (warningContent != null) warningContent.SetActive(true);

            if (popupCard != null)
                popupCard.DOPunchScale(Vector3.one * 0.05f, 0.2f, 1, 0.5f);
        }
        else
        {
            // Second click: confirm failure -> deduct life & show LosePanelUI
            if (outOfSpacePanel != null) outOfSpacePanel.SetActive(false);
            if (quitButton != null) quitButton.SetActive(false);

            if (LevelResultManager.Instance != null)
                LevelResultManager.Instance.ShowLose();
        }
    }
    private void ShowNotEnoughCoins()
    {
        if (notEnoughUI == null) return;
        notEnoughUiSequence?.Kill();
        notEnoughUI.gameObject.SetActive(true);
        notEnoughUI.alpha = 0f;

        notEnoughUiSequence = DOTween.Sequence()
            .Append(notEnoughUI.DOFade(1f, 0.2f))
            .AppendInterval(notEnoughVisibleTime)
            .Append(notEnoughUI.DOFade(0f, 0.3f))
            .OnComplete(() => notEnoughUI.gameObject.SetActive(false));
    }
}
