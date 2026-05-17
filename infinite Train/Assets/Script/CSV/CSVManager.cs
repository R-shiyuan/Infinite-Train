using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
public class CSVManager : MonoBehaviour
{
    public static CSVManager Instance { get; private set; }

    private Dictionary<string, List<DialogueRow>> dialogueLibrary = new();

    private Dictionary<string, string> plotBackgroundMap = new Dictionary<string, string>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllPlotFiles();
        LoadBackgroundConfig();
    }

    private void LoadAllPlotFiles()
    {
        TextAsset[] files = Resources.LoadAll<TextAsset>("Data");

        foreach (TextAsset file in files)
        {
            if (file.name.Contains("Plot_"))
                ParseCSV(file.text);
        }
    }

    private void LoadBackgroundConfig()
    {
        TextAsset bgFile = Resources.Load<TextAsset>("Data/Plot_Background");
        if (bgFile == null)
        {
            Debug.LogWarning("未找到 Plot_Background.csv，背景切换功能不可用");
            return;
        }

        string[] lines = bgFile.text.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 2) return;

        // 解析表头（第一行），检查列名（可选）
        string[] headers = lines[0].Split(',');
        // 假设第一列是 plotID，第二列是 BD_ID（或 backgroundID）

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            // 使用简单分割（注意：如果值中包含逗号，需要更复杂处理，但这里假设没有）
            string[] parts = line.Split(',');
            if (parts.Length < 2) continue;

            string plotID = parts[0].Trim();
            string bgID = parts[1].Trim();

            // 只存储非空的背景ID
            if (!string.IsNullOrEmpty(plotID) && !string.IsNullOrEmpty(bgID))
            {
                // 注意：如果同一个 plotID 出现多次，后面的会覆盖前面的（通常不应重复）
                plotBackgroundMap[plotID] = bgID;
            }
        }

        Debug.Log($"已加载 {plotBackgroundMap.Count} 条背景配置");
    }

    private void ParseCSV(string csvText)
    {
        string[] lines = csvText.Split(new[] { "\r\n", "\r", "\n" },
            System.StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length <= 1) return;

        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = Regex.Split(lines[i], ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
            if (cols.Length < 8) continue;

            try
            {
                DialogueRow row = new DialogueRow
                {
                    plotID = cols[0].Trim(),
                    lineIndex = int.TryParse(cols[1], out int idx) ? idx : 0,
                    actorID = cols[2].Trim(),
                    actorName = cols[3].Trim(),
                    express = cols[4].Trim(),
                    pos = cols[5].Trim(),
                    state = cols[6].Trim(),
                    text = cols[7].Trim().Replace("\"", "")
                };

                if (!dialogueLibrary.ContainsKey(row.plotID))
                    dialogueLibrary[row.plotID] = new List<DialogueRow>();

                dialogueLibrary[row.plotID].Add(row);
            }
            catch { }
        }
    }

    public List<DialogueRow> GetPlot(string plotID)
    {
        if (dialogueLibrary.ContainsKey(plotID))
            return dialogueLibrary[plotID].OrderBy(x => x.lineIndex).ToList();

        return null;
    }

    public string GetBackgroundID(string plotID)
    {
        plotBackgroundMap.TryGetValue(plotID, out string bgID);
        return bgID;
    }
}