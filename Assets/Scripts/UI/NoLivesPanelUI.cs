using UnityEngine;
using DG.Tweening;

public class NoLivesPanelUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject noLivesUiPanel;
    [SerializeField] private CanvasGroup bgPanel;
    [SerializeField] private RectTransform popupPanel;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float dropOffset = 1500f;

    [Header("Refill Settings")]
    [SerializeField] private int refillCost = 900;

    private Vector2 originalPosition;

    private void Awake()
    {
        if (popupPanel != null)
        {
            originalPosition = popupPanel.anchoredPosition;
            popupPanel.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + dropOffset);
        }

        if (bgPanel != null)
        {
            bgPanel.alpha = 0f;
            bgPanel.blocksRaycasts = false;
        }

        if (noLivesUiPanel != null)
            noLivesUiPanel.SetActive(false);
    }

    public void Show()
    {
        if (noLivesUiPanel != null)
            noLivesUiPanel.SetActive(true);

        if (bgPanel != null)
        {
            bgPanel.DOKill();
            bgPanel.blocksRaycasts = true;
            bgPanel.DOFade(1f, animationDuration).SetUpdate(true);
        }

        if (popupPanel != null)
        {
            popupPanel.DOKill();
            popupPanel.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + dropOffset);
            popupPanel.DOAnchorPos(originalPosition, animationDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }
    }

    public void OnCloseClicked()
    {
        if (bgPanel != null)
        {
            bgPanel.DOKill();
            bgPanel.blocksRaycasts = false;
            bgPanel.DOFade(0f, animationDuration).SetUpdate(true);
        }

        if (popupPanel != null)
        {
            popupPanel.DOKill();
            popupPanel.DOAnchorPos(new Vector2(originalPosition.x, originalPosition.y + dropOffset), animationDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    if (noLivesUiPanel != null)
                        noLivesUiPanel.SetActive(false);
                });
        }
        else if (noLivesUiPanel != null)
        {
            noLivesUiPanel.SetActive(false);
        }
    }

    public void OnRefillClicked()
    {
        if (LivesManager.Instance == null) return;

        if (LivesManager.Instance.TryRefillLives(refillCost))
        {
            Debug.Log("Lives refilled to 5!");
            OnCloseClicked();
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
}