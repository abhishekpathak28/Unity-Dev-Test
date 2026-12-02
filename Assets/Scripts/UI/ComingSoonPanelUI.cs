using UnityEngine;
using DG.Tweening;

public class ComingSoonPanelUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private CanvasGroup panelCanvasGroup;

    [Header("Animation Settings (Total = 1.0s)")]
    [SerializeField] private float slideOffset = 800f;
    [SerializeField] private float slideInDuration = 0.3f;
    [SerializeField] private float holdDuration = 0.4f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    private Vector2 originalPosition;
    private Sequence activeSequence;

    private void Awake()
    {
        if (panelRect != null)
            originalPosition = panelRect.anchoredPosition;

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
           // panelCanvasGroup.blocksRaycasts = false;
        }

        if (panelRect != null)
            panelRect.gameObject.SetActive(false);
    }
    public void ShowFromLeft()
    {
        PlayAnimation(-Mathf.Abs(slideOffset));
    }
    public void ShowFromRight()
    {
        PlayAnimation(Mathf.Abs(slideOffset));
    }

    private void PlayAnimation(float startOffsetX)
    {
        if (panelRect == null || panelCanvasGroup == null) return;

        activeSequence?.Kill();

        panelRect.gameObject.SetActive(true);
        panelRect.anchoredPosition = new Vector2(originalPosition.x + startOffsetX, originalPosition.y);
        panelCanvasGroup.alpha = 1f;
        panelCanvasGroup.blocksRaycasts = false;

        activeSequence = DOTween.Sequence()
            .SetUpdate(true)
            .Append(panelRect.DOAnchorPos(originalPosition, slideInDuration).SetEase(Ease.Linear))
            .AppendInterval(holdDuration)
            .Append(panelCanvasGroup.DOFade(0f, fadeOutDuration).SetEase(Ease.InQuad))
            .OnComplete(() => panelRect.gameObject.SetActive(false));
    }

    private void OnDisable()
    {
        activeSequence?.Kill();
    }
}