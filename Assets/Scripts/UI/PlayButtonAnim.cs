using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayButtonAnim : MonoBehaviour
{
    [Header("Idle Breathing Animation")]
    [SerializeField] private TextMeshProUGUI playText;
    [SerializeField] private float idleScaleMultiplier = 1.05f;
    [SerializeField] private float idleDuration = 0.8f;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = playText.transform.localScale;
        StartIdleAnim();
    }

    private void StartIdleAnim()
    {
        playText.transform.DOScale(originalScale*idleScaleMultiplier,idleDuration).SetEase(Ease.InOutSine)
        .SetLoops(-1,LoopType.Yoyo).SetUpdate(true);
    }
}
