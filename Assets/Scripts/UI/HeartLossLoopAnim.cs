using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class HeartLossLoopAnim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image redHeart;
    [SerializeField] private Transform darkHeartParent;

    [Header("Timing")]
    [SerializeField] private float startDelay = 0.25f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shrinkDuration = 0.35f;
    [SerializeField] private float loopPause = 0.5f;

    [Header("Shake Settings")] 
    [SerializeField] private float shakeStrength = 10f;
    [SerializeField] private float shakeRotationStrength = 15f;
    [SerializeField] private int shakeVibrato = 8;

    private RectTransform heartRect;
    private Vector2 originalPos;
    private Sequence loopSequence;

    private void Awake()
    {
        if (redHeart == null) redHeart = GetComponent<Image>();
        heartRect = redHeart.rectTransform;
        originalPos = heartRect.anchoredPosition;

        if (darkHeartParent == null)
            darkHeartParent = heartRect.parent;
    }

    private void OnEnable()
    {
        PlayLoop();
    }

    private void OnDisable()
    {
        loopSequence?.Kill();
        ResetHeartState();
    }

    private void PlayLoop()
    {
        loopSequence?.Kill();
        ResetHeartState();

        loopSequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLoops(-1, LoopType.Restart);

        loopSequence.AppendCallback(ResetHeartState);
        loopSequence.AppendInterval(startDelay);


        loopSequence.Append(heartRect.DOShakeAnchorPos(shakeDuration, shakeStrength, shakeVibrato, 90f));
        loopSequence.Join(heartRect.DOShakeRotation(shakeDuration, new Vector3(0, 0, shakeRotationStrength), shakeVibrato));
        loopSequence.Join(heartRect.DOScale(1.2f, shakeDuration * 0.5f).SetEase(Ease.OutQuad));

        
        loopSequence.Append(heartRect.DOScale(Vector3.zero, shrinkDuration).SetEase(Ease.InBack));
        loopSequence.Join(redHeart.DOFade(0f, shrinkDuration));

      /*  loopSequence.AppendCallback(() =>
        {
            if (darkHeartParent != null)
            {
                darkHeartParent.DOKill();
                darkHeartParent.localScale = Vector3.one;
                darkHeartParent.DOPunchScale(Vector3.one * 0.15f, 0.2f, 1, 0.5f).SetUpdate(true);
            }
        });*/

        loopSequence.AppendInterval(loopPause);
    }

    private void ResetHeartState()
    {
        if (heartRect == null || redHeart == null) return;

        heartRect.DOKill();
        redHeart.DOKill();

        heartRect.anchoredPosition = originalPos;
        heartRect.localScale = Vector3.one;
        heartRect.localRotation = Quaternion.identity;

        Color c = redHeart.color;
        c.a = 1f;
        redHeart.color = c;
    }
}
