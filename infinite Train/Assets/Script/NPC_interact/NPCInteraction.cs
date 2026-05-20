using UnityEngine;

public class NPCInteraction : MonoBehaviour, Interactable
{
    private NPC npc;

    [Header("剧情节点（StoryManager）")]
    public StoryNode npcStoryNode;

    void Awake()
    {
        npc = GetComponent<NPC>();
    }

    public void OnInteract()
    {
        if (npc == null)
        {
            Debug.LogError("NPC 不存在");
            return;
        }

        if (!npc.CanInteract())
        {
            return;
        }

        if (npcStoryNode == null)
        {
            Debug.LogError($"NPC {name} 未配置 StoryNode");
            return;
        }
        Debug.Log($"StoryManager.Instance before call: {StoryManager.Instance}");
        npc.BeginConversation();
        StoryManager.Instance.TriggerNode(npcStoryNode, npc);
    }
}