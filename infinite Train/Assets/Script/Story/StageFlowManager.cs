using UnityEngine;

public class StageFlowManager : MonoBehaviour
{
    public static StageFlowManager Instance;

    private StageData currentStage;
    private NPC currentNPC;

    private void Awake()
    {
        Instance = this;
    }

    public void StartStage(StageData stage, NPC npc)
    {
        currentStage = stage;
        currentNPC = npc;

        if (stage == null) return;

        StoryManager.Instance.MarkStagePlayed(stage.stageID);

        if (!string.IsNullOrEmpty(stage.enterPlotID))
        {
            DialogueSequenceController.Instance.StartPlot(
                npc,
                stage.enterPlotID,
                OnStageFinished
            );
        }
        else
        {
            OnStageFinished();
        }
    }

    private void OnStageFinished()
    {
        if (currentStage == null) return;

        foreach (var next in currentStage.unlockStages)
        {
            StoryManager.Instance.MarkStagePlayed(next);
        }

        Debug.Log("StageÍê³É: " + currentStage.stageID);

        currentStage = null;
        currentNPC = null;
    }
}