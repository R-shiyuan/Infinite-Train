using UnityEngine;
using System;

public class DialogueSequenceController : MonoBehaviour
{
    public static DialogueSequenceController Instance;

    private NPC currentNPC;
    private string currentPlotID;
    private Action onDialogueComplete;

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
    /// 开始剧情流程：查找车窗 -> 加载背景图片 -> 播放车窗动画 -> 启动对话
    /// </summary>
    public void StartPlot(NPC npc, string plotID, Action onComplete)
    {
        Debug.Log($"StartPlot called: npc={npc?.name}, plotID={plotID}");
        if (npc == null)
        {
            Debug.LogError("DialogueSequenceController: NPC 为空");
            onComplete?.Invoke();
            return;
        }

        currentNPC = npc;
        currentPlotID = plotID;
        onDialogueComplete = onComplete;

        // 1. 查找最近的窗口
        Transform window = FindNearestWindow(npc);
        Debug.Log($"FindNearestWindow result: {window != null}");
        if (window == null)
        {
            Debug.LogWarning("未找到车窗（Tag=Window），直接开始对话");
            StartDialogue();
            return;
        }

        // 2. 从 CSV 获取背景 ID
        string bgID = CSVManager.Instance.GetBackgroundID(plotID);
        Debug.Log($"GetBackgroundID result: {bgID}");
        if (string.IsNullOrEmpty(bgID))
        {
            Debug.LogWarning($"剧情 {plotID} 未配置背景（CSV 中无对应 BD_ID），直接开始对话");
            StartDialogue();
            return;
        }

        // 3. 加载背景 Sprite（图片需放在 Resources/Backgrounds/ 下，文件名 = bgID.png）
        string bgPath = "Backgrounds/" + bgID;
        Sprite background = Resources.Load<Sprite>(bgPath);
        if (background == null)
        {
            Debug.LogError($"背景图加载失败：{bgPath}，请确保图片在 Resources/Backgrounds/ 且文件名称为 {bgID}.png");
            StartDialogue();
            return;
        }
        Debug.Log("即将播放车窗动画");
        // 4. 播放车窗动画，动画结束后启动对话
        // 注意：CinemaTransitionManager.Play 的第三个参数应为 Action onReady
        // 如果你当前的 CinemaTransitionManager 没有该重载，请按之前指导添加
        CinemaTransitionManager.Instance.Play(window, background, StartDialogue);
    }

    /// <summary>
    /// 启动对话（由动画回调触发）
    /// </summary>
    private void StartDialogue()
    {
        Debug.Log($"StartDialogue called: currentPlotID={currentPlotID}");
        if (string.IsNullOrEmpty(currentPlotID))
        {
            Debug.LogError("DialogueSequenceController: 没有有效的 plotID 可以播放");
            FinishPlot();
            return;
        }

        DialogueBridge.Instance.PlayPlot(currentPlotID, OnDialogueFinished);
    }

    /// <summary>
    /// 对话结束回调（由 DialogueBridge 调用）
    /// </summary>
    private void OnDialogueFinished()
    {
        // 通知 NPC 结束对话（会调用 CinemaTransitionManager.End() 播放反向动画并清除车窗）
        if (currentNPC != null)
            currentNPC.EndConversation();

        FinishPlot();
    }

    /// <summary>
    /// 清理状态并触发外部回调
    /// </summary>
    private void FinishPlot()
    {
        onDialogueComplete?.Invoke();
        onDialogueComplete = null;
        currentNPC = null;
        currentPlotID = null;
    }

    /// <summary>
    /// 查找离 NPC 最近的窗口（根据 BoxCollider2D 边界距离）
    /// </summary>
    private Transform FindNearestWindow(NPC npc)
    {
        GameObject[] windows = GameObject.FindGameObjectsWithTag("Window");
        Transform nearest = null;
        float minDistSqr = float.MaxValue;
        Vector3 npcPos = npc.GetVisualCenterPosition();

        foreach (GameObject win in windows)
        {
            BoxCollider2D col = win.GetComponent<BoxCollider2D>();
            if (col == null) continue;

            Vector3 closestPoint = col.bounds.ClosestPoint(npcPos);
            float d2 = (closestPoint - npcPos).sqrMagnitude;
            if (d2 < minDistSqr)
            {
                minDistSqr = d2;
                nearest = win.transform;
            }
        }
        return nearest;
    }
}
