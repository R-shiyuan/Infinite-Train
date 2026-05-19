using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCPlotController : MonoBehaviour
{
    [Header("NPC唯一ID")]
    public string npcID;

    [Header("剧情节点")]
    public List<PlotStep> steps = new List<PlotStep>();

    private NPC npc;

    private void Awake()
    {
        npc = GetComponent<NPC>();
    }

    public void OnNPCClick()
    {
        EvaluateState();
    }

    // =========================================================
    // 核心：状态驱动决策
    // =========================================================
    public void EvaluateState()
    {
        foreach (var step in steps)
        {
            if (PlotConditionChecker.CanExecuteStep(this, step))
            {
                ExecuteStep(step);
                return;
            }
        }

        ShowBlockedHint();
    }

    // =========================================================
    // 执行节点
    // =========================================================
    void ExecuteStep(PlotStep step)
    {
        switch (step.stepType)
        {
            case PlotStepType.Dialogue:
                DialogueSequenceController.Instance.StartPlot(
                    npc,
                    step.plotID,
                    OnStepFinished
                );
                break;

            case PlotStepType.MiniGame:
                string currentScene = SceneManager.GetActiveScene().name;
                MiniGameManager.Instance.Play(step.miniGameID, currentScene, () =>
                {
                    // 可选：设置解锁标志
                    if (!string.IsNullOrEmpty(step.unlockKey))
                        GlobalManager.Instance.SetWorldState(step.unlockKey, true);

                    // 必须调用，以继续后续步骤
                    OnStepFinished();
                });
                break;

            case PlotStepType.UnlockNPC:
                GlobalManager.Instance.SetWorldState(step.unlockKey, true);
                OnStepFinished();
                break;

            case PlotStepType.UnlockItem:
                GlobalManager.Instance.SetWorldState(step.unlockKey, true);
                OnStepFinished();
                break;

            case PlotStepType.FinishNPC:
                GlobalManager.Instance.SetWorldState(npcID + "_finished", true);
                OnStepFinished();
                break;
        }
    }

    // =========================================================
    // Step完成回调（不再 +1 index）
    // =========================================================
    void OnStepFinished()
    {
        Debug.Log($"NPC {npcID} Step 完成");
    }

    // =========================================================
    // 阻塞提示
    // =========================================================
    void ShowBlockedHint()
    {
        Debug.Log($"NPC {npcID} 当前无可执行剧情");

    }
}