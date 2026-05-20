using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public string nextSceneName;

    private void Start()
    {
        //Time.timeScale = 0f;
    }
    public void Again()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Next()
    {
        // 从当前场景名称中提取 gameID（假设场景名格式为 "Scene_Game_XXX"）
        Time.timeScale = 1.0f;
        string sceneName = SceneManager.GetActiveScene().name;
        string prefix = "Scene_Game_";
        if (sceneName.StartsWith(prefix))
        {
            string gameID = sceneName.Substring(prefix.Length);
            MiniGameManager.Instance.FinishGame(gameID);
        }
        else
        {
            Debug.LogError($"当前场景 {sceneName} 不是小游戏场景，无法自动提取 gameID");
        }
    }
    public void OkIGetIt()
    {
        Time.timeScale = 1.0f;
        this.gameObject.SetActive(false);
    }
}
