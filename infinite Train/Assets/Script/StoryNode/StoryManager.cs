
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    [Header("初始剧情节点（可选，用于自动开始）")]
    public StoryNode startNode;

    private StoryNode currentNode;

    private HashSet<string> completedNodes =
        new HashSet<string>();

    private bool isExecuting = false;

    // 当前触发剧情的 NPC
    private NPC currentCaller;

    //========================================================
    // 初始化
    //========================================================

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
        {
            TriggerNode(startNode, null);
        }
    }

    //========================================================
    // 触发剧情节点
    //========================================================

    public void TriggerNode(
        StoryNode node,
        NPC caller = null
    )
    {
        //----------------------------------------------------
        // 安全日志
        //----------------------------------------------------

        string callerName =
            caller != null && caller.gameObject != null
            ? caller.name
            : "NULL";

        Debug.Log(
            $"TriggerNode 入口: " +
            $"node={node?.nodeID}, " +
            $"isExecuting={isExecuting}, " +
            $"caller={callerName}"
        );

        //----------------------------------------------------
        // 基础检查
        //----------------------------------------------------

        if (isExecuting)
        {
            Debug.LogWarning("正在执行剧情节点，稍后重试");
            return;
        }

        if (node == null)
        {
            Debug.LogError("TriggerNode 参数 node 为空");

            if (caller != null && caller.gameObject != null)
            {
                caller.EndConversation();
            }

            return;
        }

        //----------------------------------------------------
        // 已完成检查
        //----------------------------------------------------

        if (completedNodes.Contains(node.nodeID))
        {
            Debug.Log($"节点 {node.nodeID} 已完成，忽略触发");

            if (caller != null && caller.gameObject != null)
            {
                caller.EndConversation();
            }

            return;
        }

        //----------------------------------------------------
        // 前置条件检查
        //----------------------------------------------------

        if (!CheckConditions(node.preConditions))
        {
            Debug.Log(
                $"节点 {node.nodeID} 前置条件不满足，无法触发"
            );

            if (caller != null && caller.gameObject != null)
            {
                caller.EndConversation();
            }

            return;
        }

        //----------------------------------------------------
        // 正式执行
        //----------------------------------------------------

        currentNode = node;
        currentCaller = caller;

        ExecuteNode(node);
    }

    //========================================================
    // 执行节点
    //========================================================

    private void ExecuteNode(StoryNode node)
    {
        isExecuting = true;

        switch (node.nodeType)
        {
            //------------------------------------------------
            // Dialogue
            //------------------------------------------------

            case NodeType.Dialogue:

                string dialogueCallerName =
                    currentCaller != null &&
                    currentCaller.gameObject != null
                    ? currentCaller.name
                    : "NULL";

                Debug.Log(
                    $"ExecuteNode Dialogue: " +
                    $"plotID={node.plotID}, " +
                    $"caller={dialogueCallerName}"
                );

                if (currentCaller == null ||
                    currentCaller.gameObject == null)
                {
                    Debug.LogError(
                        "Dialogue 节点需要有效 NPC caller"
                    );

                    OnNodeComplete(node);

                    return;
                }

                if (DialogueSequenceController.Instance == null)
                {
                    Debug.LogError(
                        "DialogueSequenceController.Instance 为空！"
                    );

                    OnNodeComplete(node);

                    return;
                }

                Debug.Log(
                    "即将调用 DialogueSequenceController.StartPlot"
                );

                DialogueSequenceController.Instance.StartPlot(
                    currentCaller,
                    node.plotID,
                    () =>
                    {
                        Debug.Log("Dialogue 回调执行");

                        if (!string.IsNullOrEmpty(node.completedFlag))
                        {
                            GlobalManager.Instance.SetWorldState(
                                node.completedFlag,
                                true
                            );
                        }

                        OnNodeComplete(node);
                    }
                );

                break;

            //------------------------------------------------
            // MiniGame
            //------------------------------------------------

            case NodeType.MiniGame:

                string currentScene =
                    SceneManager.GetActiveScene().name;

                MiniGameManager.Instance.Play(
                    node.miniGameID,
                    currentScene,
                    () =>
                    {
                        Debug.Log(
                            $"MiniGame 完成: {node.miniGameID}"
                        );

                        if (!string.IsNullOrEmpty(node.completedFlag))
                        {
                            GlobalManager.Instance.SetWorldState(
                                node.completedFlag,
                                true
                            );
                        }

                        OnNodeComplete(node);
                    }
                );

                break;

            //------------------------------------------------
            // SetFlag
            //------------------------------------------------

            case NodeType.SetFlag:

                Debug.Log(
                    $"SetFlag: {node.setFlagKey} = {node.setFlagValue}"
                );

                GlobalManager.Instance.SetWorldState(
                    node.setFlagKey,
                    node.setFlagValue
                );

                OnNodeComplete(node);

                break;

            //------------------------------------------------
            // UnlockNPC
            //------------------------------------------------

            case NodeType.UnlockNPC:

                Debug.Log(
                    $"UnlockNPC: {node.unlockNPCKey}"
                );

                GlobalManager.Instance.SetWorldState(
                    node.unlockNPCKey,
                    true
                );

                OnNodeComplete(node);

                break;

            //------------------------------------------------
            // Branch
            //------------------------------------------------

            case NodeType.Branch:

                isExecuting = false;

                StoryNode nextNode =
                    GetNextNode(node);

                if (nextNode != null)
                {
                    TriggerNode(nextNode, currentCaller);
                }
                else
                {
                    Debug.Log("分支节点无后续，剧情结束");

                    if (currentCaller != null &&
                        currentCaller.gameObject != null)
                    {
                        currentCaller.EndConversation();
                    }

                    currentCaller = null;
                }

                break;
        }
    }

    //========================================================
    // 节点完成
    //========================================================

    private void OnNodeComplete(
        StoryNode completedNode
    )
    {
        //----------------------------------------------------
        // 记录完成
        //----------------------------------------------------

        if (!completedNodes.Contains(completedNode.nodeID))
        {
            completedNodes.Add(completedNode.nodeID);
        }

        //----------------------------------------------------
        // 安全结束对话
        //----------------------------------------------------

        if (currentCaller != null &&
            currentCaller.gameObject != null)
        {
            currentCaller.EndConversation();
        }

        //----------------------------------------------------
        // 解锁执行状态
        //----------------------------------------------------

        isExecuting = false;

        //----------------------------------------------------
        // 获取后继节点
        //----------------------------------------------------

        StoryNode nextNode =
            GetNextNode(completedNode);

        //----------------------------------------------------
        // MiniGame 返回后
        // caller 已失效
        //----------------------------------------------------

        NPC nextCaller = currentCaller;

        if (completedNode.nodeType ==
            NodeType.MiniGame)
        {
            nextCaller = null;
        }

        //----------------------------------------------------
        // 执行后继
        //----------------------------------------------------

        if (nextNode != null)
        {
            TriggerNode(nextNode, nextCaller);
        }
        else
        {
            Debug.Log("剧情链结束，无下一个节点");

            currentCaller = null;
        }
    }

    //========================================================
    // 获取下一个节点
    //========================================================

    private StoryNode GetNextNode(
        StoryNode fromNode
    )
    {
        //----------------------------------------------------
        // 优先检查分支
        //----------------------------------------------------

        if (fromNode.branches != null)
        {
            foreach (var branch in fromNode.branches)
            {
                if (CheckConditions(branch.conditions))
                {
                    return branch.targetNode;
                }
            }
        }

        //----------------------------------------------------
        // 默认后继
        //----------------------------------------------------

        return fromNode.defaultNextNode;
    }

    //========================================================
    // 条件检查
    //========================================================

    private bool CheckConditions(
        List<StoryCondition> conditions
    )
    {
        if (conditions == null ||
            conditions.Count == 0)
        {
            return true;
        }

        foreach (var cond in conditions)
        {
            switch (cond.type)
            {
                //--------------------------------------------
                // WorldState
                //--------------------------------------------

                case ConditionType.WorldState:

                    bool current =
                        GlobalManager.Instance.GetWorldState(
                            cond.key
                        );

                    if (current != cond.expectedValue)
                    {
                        return false;
                    }

                    break;

                //--------------------------------------------
                // NPCStep
                //--------------------------------------------

                case ConditionType.NPCStep:

                    int step =
                        PlotStateManager.Instance.GetStep(
                            cond.key
                        );

                    if (step < cond.requiredStep)
                    {
                        return false;
                    }

                    break;

                //--------------------------------------------
                // MiniGameComplete
                //--------------------------------------------

                case ConditionType.MiniGameComplete:

                    if (!MiniGameManager.Instance.IsCompleted(
                        cond.key
                    ))
                    {
                        return false;
                    }

                    break;
            }
        }

        return true;
    }

    //========================================================
    // 存档接口（预留）
    //========================================================

    public string GetSaveData()
    {
        return "";
    }

    public void LoadSaveData(string data)
    {

    }
}
