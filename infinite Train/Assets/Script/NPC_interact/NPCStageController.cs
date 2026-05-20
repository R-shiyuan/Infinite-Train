using UnityEngine;

public class NPCStageController : MonoBehaviour
{
    [Header("NPC唯一ID")]
    public string npcID;

    [Header("当前触发Stage")]
    public StageData currentStage;

    [Header("交互提示")]
    public GameObject interactIcon;

    private void Update()
    {
        RefreshState();
    }

    void RefreshState()
    {
        if (StoryManager.Instance == null || currentStage == null)
            return;

        bool canInteract = CanInteract();

        // 只控制提示
        if (interactIcon != null)
            interactIcon.SetActive(canInteract);
    }

    public bool CanInteract()
    {
        if (currentStage == null) return false;

        return !StoryManager.Instance.HasStagePlayed(currentStage.stageID);
    }

    public void Trigger()
    {
        if (!CanInteract()) return;

        StageFlowManager.Instance.StartStage(
            currentStage,
            GetComponent<NPC>()
        );
    }
}