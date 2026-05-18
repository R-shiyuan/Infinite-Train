using UnityEngine;

public class NPCInteraction : MonoBehaviour, Interactable
{
    private NPC npc;
    private NPCStageController controller;

    private void Awake()
    {
        npc = GetComponent<NPC>();
        controller = GetComponent<NPCStageController>();
    }

    public void OnInteract()
    {
        if (npc == null || controller == null) return;
        if (!gameObject.activeInHierarchy) return;

        if (!controller.CanInteract()) return;

        npc.BeginConversation();
        controller.Trigger();
    }
}