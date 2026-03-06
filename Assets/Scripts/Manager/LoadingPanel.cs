using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingPanel : MonoBehaviour
{
    public static LoadingPanel Instance;
    [SerializeField] private GameObject loadingPanel;
    void Awake() 
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    public void ShowPanel()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);
    }
    public void HidePanel()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
    }
    public void Load(string scene)
    {
        ShowPanel();
        StartCoroutine(LoadAsynchronously(scene));
    }
    public void Load(int scene)
    {
        ShowPanel();
        StartCoroutine(LoadAsynchronously(scene));
    }
    private IEnumerator LoadAsynchronously(string sceneName)
    {
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);
        async.allowSceneActivation = false;
        while (!async.isDone)
        {
            if(async.progress >= 0.9f)
            {
              yield return new WaitForSeconds(1f);
              async.allowSceneActivation = true;
            }
            yield return null;
        }
        HidePanel();
    }
    private IEnumerator LoadAsynchronously(int scene)
    {
        AsyncOperation async = SceneManager.LoadSceneAsync(scene);
        while (!async.isDone)
        {
            yield return null;
        }
        HidePanel();
    }
}
