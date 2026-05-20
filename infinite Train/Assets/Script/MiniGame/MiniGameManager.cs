using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;

public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance;

    private HashSet<string> completedGames = new HashSet<string>();
    private string currentGameID;
    private string returnSceneName;
    private Action onCompleteCallback;
    private bool isPlaying = false;
    private bool isLoading = false;

    // 存储玩家触发小游戏时的位置
    private Vector3 savedPlayerPosition;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 开始一个小游戏
    /// </summary>
    /// <param name="gameID">小游戏标识，必须与场景名 "Scene_Game_{gameID}" 匹配</param>
    /// <param name="returnScene">小游戏结束后要返回的场景名称（通常为当前车厢场景）</param>
    /// <param name="onComplete">小游戏完成后的回调（在返回场景加载完成后执行）</param>
    public void Play(string gameID, string returnScene, Action onComplete)
    {
        if (isPlaying || isLoading || !string.IsNullOrEmpty(currentGameID))
        {
            Debug.LogWarning($"Play: 强制清理上一次小游戏 {currentGameID} 的残留状态");
            // 取消可能残留的场景加载事件订阅
            SceneManager.sceneLoaded -= OnReturnSceneLoaded;
            SceneManager.sceneLoaded -= OnCancelSceneLoaded;
            // 重置所有状态变量
            isPlaying = false;
            isLoading = false;
            currentGameID = null;
            returnSceneName = null;
            onCompleteCallback = null;
        }

        if (isLoading)
        {
            Debug.LogWarning("Play: 上次小游戏未正常完成，强制清理状态");
            SceneManager.sceneLoaded -= OnReturnSceneLoaded;
            isLoading = false;
        }
        if (isPlaying)
        {
            Debug.LogWarning($"MiniGameManager: 小游戏 [{currentGameID}] 尚未结束，无法开始新的 [{gameID}]");
            return;
        }

        if (string.IsNullOrEmpty(gameID) || string.IsNullOrEmpty(returnScene))
        {
            Debug.LogError("MiniGameManager.Play: gameID 或 returnScene 为空");
            onComplete?.Invoke();
            return;
        }

        // 保存玩家当前位置（用于返回时恢复）
        if (PlayerController.Instance != null)
        {
            savedPlayerPosition = PlayerController.Instance.transform.position;
            Debug.Log($"MiniGameManager: 保存玩家位置 {savedPlayerPosition}");
        }
        else
        {
            Debug.LogWarning("MiniGameManager: 无法获取 PlayerController 实例，将不会恢复位置");
        }

        string sceneName = "Scene_Game_" + gameID;
        if (!IsSceneInBuild(sceneName))
        {
            Debug.LogError($"小游戏场景 [{sceneName}] 未添加到 Build Settings，无法加载");
            onComplete?.Invoke();
            return;
        }

        currentGameID = gameID;
        returnSceneName = returnScene;
        onCompleteCallback = onComplete;
        isPlaying = true;

        // 使用 SceneFade 实现过渡动画（如果有）
        if (SceneFade.Instance != null)
            SceneFade.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);

        Debug.Log($"MiniGameManager: 开始小游戏 [{gameID}]，加载场景 [{sceneName}]，返回场景 [{returnScene}]");
    }

    /// <summary>
    /// 由小游戏场景内部调用，通知管理器小游戏已完成
    /// </summary>
    public void FinishGame(string gameID)
    {
        if (!isPlaying)
        {
            Debug.LogWarning($"MiniGameManager: 当前没有进行中的小游戏，无法完成 [{gameID}]");
            return;
        }

        if (gameID != currentGameID)
        {
            Debug.LogWarning($"MiniGameManager: 完成的游戏ID [{gameID}] 与当前游戏 [{currentGameID}] 不匹配，忽略");
            return;
        }

        completedGames.Add(gameID);
        Debug.Log($"MiniGameManager: 小游戏 [{gameID}] 已完成");

        if (isLoading)
        {
            Debug.LogWarning($"FinishGame: isLoading 为 true，但当前游戏 {gameID} 需要完成，强制重置状态");
            // 强制重置，避免卡死
            isLoading = false;
            // 注意：可能还需要清理之前的订阅
            SceneManager.sceneLoaded -= OnReturnSceneLoaded;
            SceneManager.sceneLoaded -= OnCancelSceneLoaded;
        }
        isLoading = true;

        // 在返回场景加载前，设置自定义出生点（PlayerSceneSpawn 会使用这个位置）
        PlayerSceneSpawn.SetCustomSpawnPoint(savedPlayerPosition);

        // 订阅场景加载完成事件
        SceneManager.sceneLoaded += OnReturnSceneLoaded;

        // 返回原场景（使用 SceneFade 过渡）
        if (SceneFade.Instance != null)
            SceneFade.Instance.LoadScene(returnSceneName);
        else
            SceneManager.LoadScene(returnSceneName);

        Debug.Log($"MiniGameManager: 返回场景 [{returnSceneName}]，将恢复玩家位置至 {savedPlayerPosition}");
    }

    private void OnReturnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnReturnSceneLoaded;
        isLoading = false;

        // 执行回调（例如继续剧情步骤）
        onCompleteCallback?.Invoke();
        Debug.Log("MiniGameManager: 返回场景加载完成，已执行回调");

        Cleanup();
    }

    private void Cleanup()
    {
        currentGameID = null;
        returnSceneName = null;
        onCompleteCallback = null;
        isPlaying = false;
        // 注意：completedGames 不清除；savedPlayerPosition 保留到下次使用前会被覆盖
    }

    /// <summary>
    /// 查询小游戏是否已完成
    /// </summary>
    public bool IsCompleted(string gameID)
    {
        return completedGames.Contains(gameID);
    }

    private bool IsSceneInBuild(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name == sceneName) return true;
        }
        return false;
    }

    /// <summary>
    /// 可选：强制取消当前小游戏（不执行回调）
    /// </summary>
    public void Cancel()
    {
        if (!isPlaying) return;
        if (isLoading) return;
        isLoading = true;
        SceneManager.sceneLoaded += OnCancelSceneLoaded;
        if (SceneFade.Instance != null)
            SceneFade.Instance.LoadScene(returnSceneName);
        else
            SceneManager.LoadScene(returnSceneName);
        Debug.Log("MiniGameManager: 取消小游戏");
    }

    private void OnCancelSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnCancelSceneLoaded;
        isLoading = false;
        Cleanup();
        Debug.Log("MiniGameManager: 小游戏已取消，未执行完成回调");
    }
}