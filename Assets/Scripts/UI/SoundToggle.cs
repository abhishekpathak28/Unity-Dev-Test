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

    public const string SoundPrefKey = "SoundOn";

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
    private void OnEnable()
    {
        isOn = PlayerPrefs.GetInt(SoundPrefKey, 1) == 1;
        UpdateHandlePosition(false);
    }
    void ToggleState()
    {
        isOn =!isOn;
        PlayerPrefs.SetInt(SoundPrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateHandlePosition(true);
        ApplySoundState();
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
    private void ApplySoundState()
    {
        // Hook your AudioManager here later, e.g.:
        // AudioManager.Instance?.SetSfxMute(!isOn);
        Debug.Log($"Sound is {(isOn ? "ON" : "OFF")}");
    }
}
