using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public GameObject gameUIRoot; // 拖入整个游戏界面的根物体

    void Start()
    {
        if (gameUIRoot != null)
            gameUIRoot.SetActive(false);

        // 订阅淡入完成事件
        SceneFade.OnFadeInComplete += OnFadeInComplete;
    }

    void OnFadeInComplete()
    {
        SceneFade.OnFadeInComplete -= OnFadeInComplete;
        if (gameUIRoot != null)
            gameUIRoot.SetActive(true);

        // 如果你需要小游戏开始时暂停，可以在这里设置 Time.timeScale = 0f
        // 注意：某些小游戏可能需要一开始就运行，则不需要暂停。
    }

    void OnDestroy()
    {
        SceneFade.OnFadeInComplete -= OnFadeInComplete;
    }
}