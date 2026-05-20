using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    [Header("初始剧情节点（可选，用于自动开始）")]
    public StoryNode startNode;

    private StoryNode currentNode;
    private HashSet<string> completedNodes = new HashSet<string>();
    private bool isExecuting = false;
    private NPC currentCaller;   // 当前触发剧情的 NPC（用于恢复对话状态）

    private void Awake()
    {
        Debug.Log("StoryManager Awake called");
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("StoryManager Instance set");
    }

    private void Start()
    {
        if (startNode != null)
            TriggerNode(startNode, null);
    }

    /// <summary>
    /// 触发剧情节点
    /// </summary>
    /// <param name="node">要触发的节点</param>
    /// <param name="caller">触发该节点的 NPC（可选，对话类节点需要）</param>
    public void TriggerNode(StoryNode node, NPC caller = null)
    {
        Debug.Log($"TriggerNode 入口: node={node?.nodeID}, isExecuting={isExecuting}, caller={caller?.name}");
        if (isExecuting) { Debug.LogWarning("正在执行剧情节点，稍后重试"); return; }
        if (node == null) { Debug.LogError("TriggerNode 参数 node 为空"); if (caller != null) caller.EndConversation(); return; }
        if (completedNodes.Contains(node.nodeID)) { Debug.Log($"节点 {node.nodeID} 已完成，忽略触发"); if (caller != null) caller.EndConversation(); return; }
        if (!CheckConditions(node.preConditions)) { Debug.Log($"节点 {node.nodeID} 前置条件不满足，无法触发"); if (caller != null) caller.EndConversation(); return; }
        if (isExecuting)
        {
            Debug.LogWarning("正在执行剧情节点，稍后重试");
            return;
        }
        if (node == null)
        {
            Debug.LogError("TriggerNode 参数 node 为空");
            if (caller != null) caller.EndConversation();
            return;
        }
        // 检查节点是否已完成
        if (completedNodes.Contains(node.nodeID))
        {
            Debug.Log($"节点 {node.nodeID} 已完成，忽略触发");
            if (caller != null) caller.EndConversation();
            return;
        }
        // 检查前置条件
        if (!CheckConditions(node.preConditions))
        {
            Debug.Log($"节点 {node.nodeID} 前置条件不满足，无法触发");
            if (caller != null) caller.EndConversation();
            return;
        }

        currentNode = node;
        currentCaller = caller;
        ExecuteNode(node);
    }

    private void ExecuteNode(StoryNode node)
    {

        isExecuting = true;

        switch (node.nodeType)
        {
            case NodeType.Dialogue:
                Debug.Log($"ExecuteNode Dialogue: plotID={node.plotID}, caller={currentCaller?.name}");
                if (currentCaller == null)
                {
                    Debug.LogError("Dialogue 节点需要传入 NPC caller，无法播放对话");
                    OnNodeComplete(node);
                    return;
                }
                if (DialogueSequenceController.Instance == null)
                {
                    Debug.LogError("DialogueSequenceController.Instance 为空！");
                    OnNodeComplete(node);
                    return;
                }
                Debug.Log("即将调用 DialogueSequenceController.StartPlot");
                DialogueSequenceController.Instance.StartPlot(currentCaller, node.plotID, () =>
                {
                    Debug.Log("Dialogue 回调执行");
                    if (!string.IsNullOrEmpty(node.completedFlag))
                        GlobalManager.Instance.SetWorldState(node.completedFlag, true);
                    OnNodeComplete(node);
                });
                break;

            case NodeType.MiniGame:
                string currentScene = SceneManager.GetActiveScene().name;
                MiniGameManager.Instance.Play(node.miniGameID, currentScene, () =>
                {
                    if (!string.IsNullOrEmpty(node.completedFlag))
                        GlobalManager.Instance.SetWorldState(node.completedFlag, true);
                    OnNodeComplete(node);
                });
                break;

            case NodeType.SetFlag:
                GlobalManager.Instance.SetWorldState(node.setFlagKey, node.setFlagValue);
                OnNodeComplete(node);
                break;

            case NodeType.UnlockNPC:
                GlobalManager.Instance.SetWorldState(node.unlockNPCKey, true);
                OnNodeComplete(node);
                break;

            case NodeType.Branch:
                isExecuting = false;
                StoryNode nextNode = GetNextNode(node);
                if (nextNode != null)
                    TriggerNode(nextNode, currentCaller);
                else
                {
                    Debug.Log("分支节点无后续，剧情结束");
                    // 释放当前 NPC 的锁定（如果存在）
                    if (currentCaller != null)
                        currentCaller.EndConversation();
                    currentCaller = null;
                }
                break;
        }
    }

    private void OnNodeComplete(StoryNode completedNode)
    {
        // 记录完成节点（Branch 类型不会走到这里）
        if (!completedNodes.Contains(completedNode.nodeID))
            completedNodes.Add(completedNode.nodeID);

        if (currentCaller != null)
            currentCaller.EndConversation();

        isExecuting = false;

        StoryNode nextNode = GetNextNode(completedNode);
        if (nextNode != null)
            TriggerNode(nextNode, currentCaller);
        else
        {
            Debug.Log("剧情链结束，无下一个节点");
            currentCaller = null;
        }
    }

    /// <summary>
    /// 根据分支条件或默认后继获取下一个节点
    /// </summary>
    private StoryNode GetNextNode(StoryNode fromNode)
    {
        // 优先检查分支（按顺序）
        if (fromNode.branches != null)
        {
            foreach (var branch in fromNode.branches)
            {
                if (CheckConditions(branch.conditions))
                    return branch.targetNode;
            }
        }
        // 无匹配分支则返回默认后继
        return fromNode.defaultNextNode;
    }

    /// <summary>
    /// 条件检查（支持 WorldState / NPCStep / MiniGameComplete）
    /// </summary>
    private bool CheckConditions(List<StoryCondition> conditions)
    {
        if (conditions == null || conditions.Count == 0)
            return true;

        foreach (var cond in conditions)
        {
            switch (cond.type)
            {
                case ConditionType.WorldState:
                    bool current = GlobalManager.Instance.GetWorldState(cond.key);
                    if (current != cond.expectedValue)
                        return false;
                    break;
                case ConditionType.NPCStep:
                    int step = PlotStateManager.Instance.GetStep(cond.key);
                    if (step < cond.requiredStep)
                        return false;
                    break;
                case ConditionType.MiniGameComplete:
                    if (!MiniGameManager.Instance.IsCompleted(cond.key))
                        return false;
                    break;
            }
        }
        return true;
    }

    // ---------- 可选：存档接口 ----------
    public string GetSaveData()
    {
        // 可以保存 completedNodes 和 currentCaller 等，但根据需求实现
        return "";
    }

    public void LoadSaveData(string data)
    {
        // 恢复剧情状态
    }
}