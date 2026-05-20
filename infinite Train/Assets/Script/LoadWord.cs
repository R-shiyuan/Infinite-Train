using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LoadWord : MonoBehaviour
{
    // 在 Inspector 里填写完整文本，用 / 分隔每一段要重新显示的内容。
    [TextArea(3, 12)]
    public string context;

    // 每显示一个字之间等待多久，数值越小打字越快。
    public float characterInterval = 0.05f;

    // 每一段完整显示后等待多久，再清空并显示下一段。
    public float paragraphInterval = 1.2f;

    // 是否在游戏开始时自动播放 context。
    public bool playOnStart = true;

    // 所有文字播放完后要切换到的场景名。
    public string nextSceneName = "car-start";

    private TextMeshProUGUI text;
    private Coroutine showCoroutine;

    private AudioSource audioSource;

    private void Awake()
    {
        // 自动寻找当前物体子物体上的 TMP 文本组件。
        text = GetComponentInChildren<TextMeshProUGUI>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (playOnStart)
        {
            Play();
        }
    }

    public void Play()
    {
        // 如果正在播放旧文本，先停掉，避免两个打字协程同时改同一个 Text。
        if (showCoroutine != null)
        {
            StopCoroutine(showCoroutine);
        }

        showCoroutine = StartCoroutine(ShowContextByParagraph());
    }

    public void SetContextAndPlay(string newContext)
    {
        context = newContext;
        Play();
    }

    private IEnumerator ShowContextByParagraph()
    {
        if (text == null)
        {
            Debug.LogWarning($"{nameof(LoadWord)} needs a TextMeshProUGUI in its children.", this);
            yield break;
        }

        List<string> paragraphs = GetContextParagraphs();
        for (int i = 0; i < paragraphs.Count; i++)
        {
            // 遇到 / 之后进入下一段：先清空，再重新打字显示。
            text.text = "";

            string paragraph = paragraphs[i];
            for (int j = 0; j < paragraph.Length; j++)
            {
                text.text += paragraph[j];

                if (characterInterval > 0f)
                {
                    yield return new WaitForSeconds(characterInterval);
                }
                else
                {
                    yield return null;
                }

                //产生声音
                audioSource.Play();
            }

            // 当前段落显示完后，停一下再进入下一段。
            if (paragraphInterval > 0f && i < paragraphs.Count - 1)
            {
                yield return new WaitForSeconds(paragraphInterval);
            }
            else
            {
                yield return null;
            }
        }

        // 所有段落都播放完后，切换到下一场景。
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private List<string> GetContextParagraphs()
    {
        // 统一处理换行，保证 Windows/Mac 的换行都能正常显示。
        string normalizedContext = string.IsNullOrEmpty(context)
            ? ""
            : context.Replace("\\n", "\n").Replace("\r\n", "\n").Replace("\r", "\n");

        // 按 / 拆分段落，空段落会被跳过，避免连续 // 时显示空白。
        string[] rawParagraphs = normalizedContext.Split('/');
        List<string> paragraphs = new List<string>();

        for (int i = 0; i < rawParagraphs.Length; i++)
        {
            string paragraph = rawParagraphs[i].Trim();
            if (!string.IsNullOrEmpty(paragraph))
            {
                paragraphs.Add(paragraph);
            }
        }

        return paragraphs;
    }
}
