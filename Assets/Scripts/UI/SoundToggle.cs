using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class SoundToggle : MonoBehaviour
{
    [SerializeField] private RectTransform handleImage;
    [SerializeField] private Button soundButton;
    [SerializeField] private Vector2 offPosition;
    [SerializeField] private Vector2 onPosition;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private Ease easeType = Ease.OutBack;

    public bool isOn = true;
    void Start()
    {
        UpdateHandlePosition(false);
        if (soundButton != null)
        {
            soundButton.onClick.AddListener(OnButtonClick);
        }
    }
    private void OnButtonClick()
    {
        ToggleState();
    }
    void ToggleState()
    {
        isOn =!isOn;
        UpdateHandlePosition(true);
    }

    // Update is called once per frame
    void UpdateHandlePosition(bool animate)
    {
        Vector2 targetPos = isOn? onPosition:offPosition;
        if (animate)
        {
            handleImage.DOAnchorPos(targetPos, duration).SetEase(easeType);
        }
        else
        {
           handleImage.anchoredPosition = targetPos;
        }
    }
}
