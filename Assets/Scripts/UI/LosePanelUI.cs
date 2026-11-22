using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LosePanelUI : MonoBehaviour
{
    [Header("Panel Animation")]
    [SerializeField] private CanvasGroup backdropGroup; // Optional: dark background overlay
    [SerializeField] private RectTransform popupCard;   // The purple/red "LEVEL FAILED!" box
    [SerializeField] private float popupDuration = 0.35f;

    [Header("Hearts (Left to Right: Index 0 to 4)")]
    [SerializeField] private Image[] redHearts;         // Child red hearts inside dark heart parents

    [Header("Life Lost Effect")]
    [SerializeField] private float delayBeforeHeartBreak = 0.25f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shrinkDuration = 0.35f;

    private Sequence currentSequence;

    public void PlayLoseAnimation(int livesBeforeLoss, int livesAfterLoss)
    {
        gameObject.SetActive(true);
        currentSequence?.Kill();

        // 1. Set hearts to their state BEFORE losing the life
        for (int i = 0; i < redHearts.Length; i++)
        {
            if (redHearts[i] == null) continue;

            redHearts[i].DOKill();
            redHearts[i].rectTransform.DOKill();

            bool wasActive = i < livesBeforeLoss;
            redHearts[i].gameObject.SetActive(wasActive);
            redHearts[i].rectTransform.localScale = Vector3.one;
            redHearts[i].rectTransform.localRotation = Quaternion.identity;

            Color c = redHearts[i].color;
            c.a = 1f;
            redHearts[i].color = c;
        }

        // 2. Animate the Lose Panel appearing
        currentSequence = DOTween.Sequence();

        if (backdropGroup != null)
        {
            backdropGroup.alpha = 0f;
            currentSequence.Join(backdropGroup.DOFade(1f, 0.25f));
        }

        if (popupCard != null)
        {
            popupCard.localScale = Vector3.zero;
            currentSequence.Join(popupCard.DOScale(Vector3.one, popupDuration).SetEase(Ease.OutBack));
        }

        // 3. Animate the specific heart being lost (revealing the dark heart parent)
        int lostHeartIndex = livesBeforeLoss - 1;
        if (livesAfterLoss < livesBeforeLoss && lostHeartIndex >= 0 && lostHeartIndex < redHearts.Length)
        {
            Image lostHeart = redHearts[lostHeartIndex];
            if (lostHeart != null)
            {
                RectTransform heartRect = lostHeart.rectTransform;
                Transform darkHeartParent = heartRect.parent;

                currentSequence.AppendInterval(delayBeforeHeartBreak);

                // Shake & slightly swell before breaking
                currentSequence.Append(heartRect.DOShakeAnchorPos(shakeDuration, 12f, 25, 90f));
                currentSequence.Join(heartRect.DOShakeRotation(shakeDuration, new Vector3(0, 0, 20f), 20));
                currentSequence.Join(heartRect.DOScale(1.2f, shakeDuration * 0.5f).SetEase(Ease.OutQuad));

                // Shrink & fade out to reveal the dark heart underneath
                currentSequence.Append(heartRect.DOScale(Vector3.zero, shrinkDuration).SetEase(Ease.InBack));
                currentSequence.Join(lostHeart.DOFade(0f, shrinkDuration));

                // Subtle punch on the dark heart parent when the red heart vanishes
                currentSequence.AppendCallback(() =>
                {
                    lostHeart.gameObject.SetActive(false);
                    if (darkHeartParent != null)
                        darkHeartParent.DOPunchScale(Vector3.one * 0.15f, 0.2f, 1, 0.5f);
                });
            }
        }
    }

    private void OnDisable()
    {
        currentSequence?.Kill();
    }
}