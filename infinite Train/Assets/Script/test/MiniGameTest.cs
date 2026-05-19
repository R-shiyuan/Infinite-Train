using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            string curScene = SceneManager.GetActiveScene().name;
            MiniGameManager.Instance.Play("FixRadio", curScene, () =>
            {
                Debug.Log("✅ MiniGameManager 测试回调成功执行！");
                // 可选：检查完成状态
                bool completed = MiniGameManager.Instance.IsCompleted("FixRadio");
                Debug.Log($"洗衣服小游戏完成状态: {completed}");
            });
        }
    }
}