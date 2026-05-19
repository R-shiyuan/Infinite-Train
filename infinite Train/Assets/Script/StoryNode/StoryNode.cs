using System.Collections.Generic;
using UnityEngine;

// 复用全局的 ConditionType（不要重复定义）
// 注意：不要在此文件中定义 ConditionType 或 Condition

[CreateAssetMenu(fileName = "NewStoryNode", menuName = "Story/StoryNode")]
public class StoryNode : ScriptableObject
{
    public string nodeID;
    public NodeType nodeType;
    public string completedFlag;
    [TextArea] public string description;

    // 对话
    public string plotID;

    // 小游戏
    public string miniGameID;

    // 设置全局标志
    public string setFlagKey;
    public bool setFlagValue;

    // 解锁 NPC（通过 PresenceController）
    public string unlockNPCKey;

    // 分支（按顺序检查，第一个满足条件的执行）
    public List<StoryBranch> branches = new List<StoryBranch>();
    public StoryNode defaultNextNode;

    // 前置条件（必须全部满足）
    public List<StoryCondition> preConditions = new List<StoryCondition>();
}

public enum NodeType
{
    Dialogue,
    MiniGame,
    SetFlag,
    UnlockNPC,
    Branch      // 纯分支节点，不执行动作，仅用于条件跳转
}

[System.Serializable]
public class StoryBranch
{
    public List<StoryCondition> conditions;
    public StoryNode targetNode;
}

// 自定义条件类，增加 expectedValue 字段，同时复用 ConditionType
[System.Serializable]
public class StoryCondition
{
    public ConditionType type;      // 复用全局枚举
    public string key;              // 对于 WorldState：标志名；对于 NPCStep：NPC ID；对于 MiniGameComplete：游戏ID
    public int requiredStep;        // 用于 NPCStep 类型（要求步骤索引 >= requiredStep）
    public bool expectedValue;      // 用于 WorldState 类型（要求标志等于此值）
}