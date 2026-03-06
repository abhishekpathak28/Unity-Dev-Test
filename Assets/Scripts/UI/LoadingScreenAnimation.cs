using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenAnimation : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private RectTransform logoRect;

    [Header("Background Panel")]
    [SerializeField] private RectTransform backgroundRect;
    [SerializeField] private RawImage bgPattern;
    [Header("Animation Settings")]
    [SerializeField] private float bgStartScale = 1.3f;
    [SerializeField] private float bgShrinkDuration = 5.0f;
    [SerializeField] private float backgroundScrollSpeed = 0.05f;
    [SerializeField] private float minimumLoadingTime = 2.0f;
    void Start()
    {
        AnimateUI();
    }

    void Update()
    {
        
    }
    void AnimateUI()
    {
        if(backgroundRect != null)
        {
            backgroundRect.localScale = new Vector3(bgStartScale,bgStartScale,bgStartScale);
            backgroundRect.DOScale(1f,bgShrinkDuration).SetEase(Ease.Linear);
        }
        if (logoRect != null)
        {
            logoRect.localScale = Vector3.zero; 
            logoRect.DOScale(1f, 0.6f).SetEase(Ease.OutBack); 
        }
        if (loadingText != null)
        {
            loadingText.transform.DOScale(1.05f, 0.8f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
    }
}
