using UnityEngine;

public class NPCInteraction : MonoBehaviour, Interactable
{
    private NPC npc;

    [Header("����ڵ㣨StoryManager��")]
    public StoryNode npcStoryNode;

    private void Awake()
    {
        npc = GetComponent<NPC>();
    }

    public void OnInteract()
    {
        if (npc == null || controller == null) return;
        if (!gameObject.activeInHierarchy) return;

        if (!npc.CanInteract())
        {
            return;
        }

        if (npcStoryNode == null)
        {
            Debug.LogError($"NPC {name} δ���� StoryNode");
            return;
        }
        Debug.Log($"StoryManager.Instance before call: {StoryManager.Instance}");
        npc.BeginConversation();
        StoryManager.Instance.TriggerNode(npcStoryNode, npc);
    }
}