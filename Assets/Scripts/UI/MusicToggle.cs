using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MusicToggle : MonoBehaviour
{
    [SerializeField] private RectTransform handleImage;
    [SerializeField] private Button musicButton;
    [SerializeField] private Vector2 offPosition;
    [SerializeField] private Vector2 onPosition;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private Ease easeType = Ease.OutBack;

    public bool isOn = true;

    public const string MusicPrefKey = "MusicOn";
    void Start()
    {
        UpdateHandlePosition(false);
        if (musicButton != null)
        {
            musicButton.onClick.AddListener(OnButtonClick);
        }
    }
    private void OnEnable()
    {
        isOn = PlayerPrefs.GetInt(MusicPrefKey, 1) == 1;
        UpdateHandlePosition(false);
    }
    private void OnButtonClick()
    {
        ToggleState();
    }
    void ToggleState()
    {
        isOn =!isOn;
        UpdateHandlePosition(true);
        PlayerPrefs.SetInt(MusicPrefKey, isOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateHandlePosition(true);
        ApplyMusicState();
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
    private void ApplyMusicState()
    {
        // Hook your AudioManager here later, e.g.:
        // AudioManager.Instance?.SetMusicMute(!isOn);
        Debug.Log($"Music is {(isOn ? "ON" : "OFF")}");
    }
}
