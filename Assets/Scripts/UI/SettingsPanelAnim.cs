using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class SettingsPanelAnim : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject settingsGameObject;
    [SerializeField] private CanvasGroup settingBgPanel;
    [SerializeField] private RectTransform settingsPanel;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float dropOffset = 1500f;


    [Header("Mode")]
    [SerializeField] private bool isGameplayScene = false;

    [Header("Are You Sure Panel (Level Scene Only)")]
    [SerializeField] private RectTransform areYouSurePanel;
    [SerializeField] private Image[] areYouSureRedHearts;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shrinkDuration = 0.35f;

    private Vector2 originalPosition;
    private Sequence heartBreakSequence;
    private bool isQuitting = false;

    void Awake()
    {
        originalPosition = settingsPanel.anchoredPosition;
        settingBgPanel.alpha = 0f;
        settingBgPanel.blocksRaycasts = false;
        settingsPanel.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + dropOffset);
        if (areYouSurePanel != null)
            areYouSurePanel.gameObject.SetActive(false);
        // settingsGameObject.SetActive(false);
    }
    public void  OpenSettings()
    {
        settingsGameObject.SetActive(true);
        settingBgPanel.blocksRaycasts = true;
        settingBgPanel.DOFade(1f,animationDuration).SetUpdate(true);
        settingsPanel.DOAnchorPos(originalPosition, animationDuration)
            .SetEase(Ease.OutBack) 
            .SetUpdate(true);

    }
    public void CloseSettings()
    {
        /*
        settingBgPanel.blocksRaycasts = false;
        settingsPanel.DOAnchorPos(new Vector2(originalPosition.x, originalPosition.y + dropOffset), animationDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true).OnComplete(()=>settingsGameObject.SetActive(false));
        settingBgPanel.DOFade(0f, animationDuration).SetUpdate(true);
        */
        if (isQuitting) return;
        CloseWithCallBack(() =>
        {
            if (isGameplayScene)
                SetGamePlayPause(false);
        });
    }
    public void OnHomeClicked()
    {
        if (areYouSurePanel != null)
        {
            isQuitting = false;
            settingsPanel.gameObject.SetActive(false);

            int currentLives = DataSaveLoadManager.GetData().currentLives;
            SyncAreYouSureHearts(currentLives);

            areYouSurePanel.DOKill();
            areYouSurePanel.gameObject.SetActive(true);
            areYouSurePanel.localScale = Vector3.zero;
            areYouSurePanel.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
            return;
        }

        CloseWithCallBack(LoadMainMenu); ;
    }
    public void OnAreYouSureResumeClicked()
    {
        if (isQuitting) return;

        CloseAreYouSureWithCallback(() =>
        {
            if (isGameplayScene)
                SetGamePlayPause(false);
        });
    }
    private void LoadMainMenu()
    {
        if (LoadingPanel.Instance != null)
            LoadingPanel.Instance.Load("MainMenu");
        else
            SceneManager.LoadScene("MainMenu");
    }
    public void OnRestartClicked()
    {
        if (isQuitting) return;
        CloseWithCallBack(() =>
        {
            if(LoadingPanel.Instance != null)
            {
                LoadingPanel.Instance.LoadAction(() =>
                {
                    if(LevelManager.Instance != null)
                    {
                        LevelManager.Instance.ReloadCurrentLevel();
                        SetGamePlayPause(false);
                    }
                });
            }
            else if(LevelManager.Instance != null)
            {
                SetGamePlayPause(false);
                LevelResultManager.Instance.RetryLevel();
            }
        });
    }
    private void CloseWithCallBack(Action onClosed)
    {
        settingBgPanel.DOKill();
        settingsPanel.DOKill();

        settingBgPanel.blocksRaycasts = true;
        settingBgPanel.DOFade(0f, animationDuration).SetUpdate(true);
        settingsPanel.DOAnchorPos(new Vector2(originalPosition.x, originalPosition.y + dropOffset), animationDuration)
            .SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
            {
                settingsGameObject.SetActive(false);
                onClosed?.Invoke();
            });
    }
    private void SetGamePlayPause(bool pause)
    {
        if(LevelManager.Instance != null)
        {
            LevelManager.Instance.IsPlaying = !pause;
        }
        if(ConveyorController.Instance != null)
        {
            ConveyorController.Instance.SetPaused(pause);
        }
    }
    public void OnAreYouSureQuitClicked()
    {

        if (isQuitting) return;
        isQuitting = true;

        int livesBefore = DataSaveLoadManager.GetData().currentLives;

        // Deduct 1 life
        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.DeductLives();
        }
        else
        {
            PlayerProgressData data = DataSaveLoadManager.GetData();
            if (data.currentLives > 0)
            {
                data.currentLives--;
                if (string.IsNullOrEmpty(data.nextLifeTime))
                    data.nextLifeTime = DateTime.Now.AddMinutes(20).ToString("o");
                DataSaveLoadManager.SaveGame(data);
            }
        }

        int livesAfter = DataSaveLoadManager.GetData().currentLives;
        int lostHeartIndex = livesBefore - 1;

        // Play the LosePanelUI heart-break animation on the lost heart
        if (livesAfter < livesBefore && areYouSureRedHearts != null &&
            lostHeartIndex >= 0 && lostHeartIndex < areYouSureRedHearts.Length &&
            areYouSureRedHearts[lostHeartIndex] != null)
        {
            Image lostHeart = areYouSureRedHearts[lostHeartIndex];
            RectTransform heartRect = lostHeart.rectTransform;
            Transform darkHeartParent = heartRect.parent;

            heartBreakSequence?.Kill();
            heartBreakSequence = DOTween.Sequence().SetUpdate(true);

            // Shake & swell
            heartBreakSequence.Append(heartRect.DOShakeAnchorPos(shakeDuration, 12f, 25, 90f));
            heartBreakSequence.Join(heartRect.DOShakeRotation(shakeDuration, new Vector3(0, 0, 20f), 20));
            heartBreakSequence.Join(heartRect.DOScale(1.2f, shakeDuration * 0.5f).SetEase(Ease.OutQuad));

            // Shrink & fade out to reveal dark heart underneath
            heartBreakSequence.Append(heartRect.DOScale(Vector3.zero, shrinkDuration).SetEase(Ease.InBack));
            heartBreakSequence.Join(lostHeart.DOFade(0f, shrinkDuration));

            // Punch dark heart parent
            heartBreakSequence.AppendCallback(() =>
            {
                lostHeart.gameObject.SetActive(false);
                if (darkHeartParent != null)
                    darkHeartParent.DOPunchScale(Vector3.one * 0.15f, 0.2f, 1, 0.5f).SetUpdate(true);
            });

            // Brief pause, then close and load MainMenu
            heartBreakSequence.AppendInterval(0.35f);
            heartBreakSequence.OnComplete(() => CloseAreYouSureWithCallback(LoadMainMenu));
        }
        else
        {
            CloseAreYouSureWithCallback(LoadMainMenu);
        }
    }
    private void SyncAreYouSureHearts(int currentLives)
    {
        if (areYouSureRedHearts == null) return;

        for (int i = 0; i < areYouSureRedHearts.Length; i++)
        {
            if (areYouSureRedHearts[i] == null) continue;

            areYouSureRedHearts[i].DOKill();
            areYouSureRedHearts[i].rectTransform.DOKill();

            areYouSureRedHearts[i].gameObject.SetActive(i < currentLives);
            areYouSureRedHearts[i].rectTransform.localScale = Vector3.one;
            areYouSureRedHearts[i].rectTransform.localRotation = Quaternion.identity;

            Color c = areYouSureRedHearts[i].color;
            c.a = 1f;
            areYouSureRedHearts[i].color = c;
        }
    }
    private void CloseAreYouSureWithCallback(Action onClosed)
    {
        settingBgPanel.DOKill();
        if (areYouSurePanel != null) areYouSurePanel.DOKill();

        settingBgPanel.blocksRaycasts = false;
        settingBgPanel.DOFade(0f, 0.25f).SetUpdate(true);

        if (areYouSurePanel != null)
        {
            areYouSurePanel.DOScale(Vector3.zero, 0.25f)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    areYouSurePanel.gameObject.SetActive(false);
                    settingsPanel.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + dropOffset);
                    settingsGameObject.SetActive(false);
                    onClosed?.Invoke();
                });
        }
        else
        {
            settingsGameObject.SetActive(false);
            onClosed?.Invoke();
        }
    }
    private void OnDisable()
    {
        heartBreakSequence?.Kill();
    }
}
