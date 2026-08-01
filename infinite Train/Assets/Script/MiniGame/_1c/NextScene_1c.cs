using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene_1c : MonoBehaviour
{
    public string nextSceneName;

    public Transform board;
    private void Start()
    {
        board.gameObject.SetActive(false);
    }
    public void NextScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        const string prefix = "Scene_Game_";

        if (MiniGameManager.Instance != null && sceneName.StartsWith(prefix))
        {
            MiniGameManager.Instance.FinishGame(sceneName.Substring(prefix.Length));
            return;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
