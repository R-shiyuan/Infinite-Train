using UnityEngine;

public class PlayerSceneSpawn : MonoBehaviour
{
    private static Vector3? customSpawnPoint = null; // 自定义出生点（静态，跨场景）

    void Start()
    {
        StartCoroutine(SpawnNextFrame());
    }

    System.Collections.IEnumerator SpawnNextFrame()
    {
        yield return null; // 等待一帧，确保场景物体全部初始化

        // 优先使用自定义出生点（例如从小游戏返回时设置）
        if (customSpawnPoint.HasValue)
        {
            transform.position = customSpawnPoint.Value;
            customSpawnPoint = null; // 使用后清除，避免影响后续场景
            Debug.Log($"PlayerSceneSpawn: 使用自定义出生点 {transform.position}");
            yield break;
        }

        // 否则使用原车门触发器逻辑
        CarSceneInfo spawnInfo = FindObjectOfType<CarSceneInfo>();
        if (spawnInfo == null)
        {
            Debug.LogError("当前场景未挂载CarSceneInfo！");
            yield break;
        }

        bool fromLeft = DoorTrigger.spawnFromLeftNextScene;
        Debug.Log($"出生点逻辑：从左门进? {fromLeft}");

        if (fromLeft)
        {
            if (spawnInfo.spawnLeft != null)
                transform.position = spawnInfo.spawnLeft.position;
            else
                Debug.LogError("spawnLeft 未绑定！");
        }
        else
        {
            if (spawnInfo.spawnRight != null)
                transform.position = spawnInfo.spawnRight.position;
            else
                Debug.LogError("spawnRight 未绑定！");
        }
    }

    /// <summary>
    /// 设置自定义出生点（供 MiniGameManager 等外部调用）
    /// </summary>
    public static void SetCustomSpawnPoint(Vector3 position)
    {
        customSpawnPoint = position;
        Debug.Log($"PlayerSceneSpawn: 设置自定义出生点 {position}");
    }
}