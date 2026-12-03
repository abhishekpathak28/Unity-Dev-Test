using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;
using System;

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

    [Header("Buttons")]
    [SerializeField] private GameObject tryAgainButton;
    [SerializeField] private GameObject refillButton;
    [SerializeField] private GameObject mainMenuButton; // Placeholder for Rewarded Ad later

    [Header("Refill Settings")]
    [SerializeField] private int refillCost = 1000;

    private Sequence currentSequence;

    public void PlayLoseAnimation(int livesBeforeLoss, int livesAfterLoss,Action onComplete =null)
    {
        gameObject.SetActive(true);
        currentSequence?.Kill();

        bool hasLivesLeft = livesAfterLoss > 0;
        if (tryAgainButton != null) tryAgainButton.SetActive(hasLivesLeft);
        if (refillButton != null) refillButton.SetActive(!hasLivesLeft);
        if (mainMenuButton != null) mainMenuButton.SetActive(!hasLivesLeft);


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


        currentSequence = DOTween.Sequence().SetUpdate(true);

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
        if (onComplete != null)
        {
            currentSequence.AppendInterval(0.4f);
            currentSequence.OnComplete(() => onComplete.Invoke());
        }
    }
    public void OnRefillButtonClicked()
    {
        bool success = false;
        if (LivesManager.Instance!=null){
            success = LivesManager.Instance.TryRefillLives(refillCost);
        }
        else
        {
            PlayerProgressData data = DataSaveLoadManager.GetData();
            if(data.totalCoins >= refillCost)
            {
                data.totalCoins -= refillCost;
                data.currentLives = 5;
                data.nextLifeTime = "";
                DataSaveLoadManager.SaveGame(data);
                success = true;
            }
        }
        if (!success)
        {
            Debug.Log("Not enough coins to refill lives!");
            return;
        }
        if (LevelResultManager.Instance != null)
        {
            LevelResultManager.Instance.RefreshCoinUIInstant();
            LevelResultManager.Instance.RetryLevel();
        }
    }
    public void OnMainMenuButtonClicked()
    {
        // Placeholder: replace with Rewarded Ad later
        OnCloseButtonClicked();
    }
    private void OnDisable()
    {
        currentSequence?.Kill();
    }
    public void OnCloseButtonClicked()
    {
        if(LoadingPanel.Instance != null)
        {
            Debug.Log("Loading thorough Loading screen");
            LoadingPanel.Instance.Load("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

}