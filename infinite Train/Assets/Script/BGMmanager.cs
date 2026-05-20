using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("允许持续播放的场景")]
    public string[] allowedScenes =
    {
        "car-start",
        "car1",
        "car2"
    };

    private void Awake()
    {
        // 防止重复
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // 切场景不销毁
        DontDestroyOnLoad(gameObject);

        // 监听场景变化
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool allowed = false;

        foreach (string sceneName in allowedScenes)
        {
            if (scene.name == sceneName)
            {
                allowed = true;
                break;
            }
        }

        // 不在允许列表里
        if (!allowed)
        {
            Destroy(gameObject);
        }
    }
}