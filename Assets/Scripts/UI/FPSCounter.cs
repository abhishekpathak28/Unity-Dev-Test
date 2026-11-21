using UnityEngine;
using TMPro;
public class FPSCounter : MonoBehaviour
{
     public TextMeshProUGUI fpsText;

    float deltaTime;
    void Start()
    {
        Application.targetFrameRate = 240;
    }
    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        float fps = 1.0f / deltaTime;
        float ms = deltaTime * 1000.0f;

        fpsText.text = string.Format("{0:0} FPS ({1:0.0} ms)", fps, ms);
    }
}
