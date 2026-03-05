using UnityEngine;
using DG.Tweening;
public class ImageWiggleEffect : MonoBehaviour
{
    [SerializeField] private RectTransform imageToWiggle;
    [Header("Denied Jiggle Settings")]
    public float jiggleDuration = 0.4f;
    public Vector3 jiggleStrength = new Vector3(0, 0, 20f); 
    public int vibrato = 10;

    [Header("Idle Sway Settings")]
    public float swayDuration = 1.5f;
    public float swayAngle = 10f;

    void Start()
    {
        StartIdleSway();
    }
    public void PlayDeniedJiggle()
    {
        if(imageToWiggle == null) return;
        imageToWiggle.DOKill();
        imageToWiggle.DOPunchRotation(jiggleStrength,jiggleDuration,vibrato,1f).OnComplete(()=>StartIdleSway());
    }
    public void StartIdleSway()
    {
        if(imageToWiggle == null) return ;
        // imageToWiggle.DOKill();
        imageToWiggle.localRotation = Quaternion.Euler(0,0,-swayAngle);
        imageToWiggle.DORotate(new Vector3(0,0,swayAngle),swayDuration).SetEase(Ease.InOutSine).SetLoops(-1,LoopType.Yoyo);
    }
}
