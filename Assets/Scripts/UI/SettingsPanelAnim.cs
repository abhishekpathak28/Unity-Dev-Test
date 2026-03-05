using UnityEngine;
using DG.Tweening;
public class SettingsPanelAnim : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject settingsGameObject;
    [SerializeField] private CanvasGroup settingBgPanel;
    [SerializeField] private RectTransform settingsPanel;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float dropOffset = 1500f;

    private Vector2 originalPosition;

    void Awake()
    {
        originalPosition = settingsPanel.anchoredPosition;
        settingBgPanel.alpha = 0f;
        settingBgPanel.blocksRaycasts = false;
        settingsPanel.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + dropOffset);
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
        settingBgPanel.blocksRaycasts = false;
        settingsPanel.DOAnchorPos(new Vector2(originalPosition.x, originalPosition.y + dropOffset), animationDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true).OnComplete(()=>settingsGameObject.SetActive(false));
        settingBgPanel.DOFade(0f, animationDuration).SetUpdate(true);
    }
}
