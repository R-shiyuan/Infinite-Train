using System.Collections.Generic;
using UnityEngine;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    private HashSet<string> playedStages = new HashSet<string>();
    private HashSet<string> flags = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MarkStagePlayed(string stageID)
    {
        if (string.IsNullOrEmpty(stageID)) return;

        if (playedStages.Add(stageID))
        {
            Debug.Log("Stage Completed: " + stageID);
        }
    }

    public bool HasStagePlayed(string stageID)
    {
        if (string.IsNullOrEmpty(stageID)) return false;
        return playedStages.Contains(stageID);
    }

    public void SetFlag(string flagID)
    {
        if (string.IsNullOrEmpty(flagID)) return;

        if (flags.Add(flagID))
        {
            Debug.Log("Flag Set: " + flagID);
        }
    }

    public bool HasFlag(string flagID)
    {
        if (string.IsNullOrEmpty(flagID)) return false;
        return flags.Contains(flagID);
    }

    public void ResetAll()
    {
        playedStages.Clear();
        flags.Clear();
        Debug.Log("Story Reset");
    }
}