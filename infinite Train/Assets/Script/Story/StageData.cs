using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Story/StageData")]
public class StageData : ScriptableObject
{
    public string stageID;

    public string enterPlotID;

    public List<string> unlockStages;
}