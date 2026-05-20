using System.Collections;
using UnityEngine;

public class PresenceController : MonoBehaviour
{
    [Header("完成后隐藏（StageID）")]
    public string finishedStageID;

    [Header("未解锁不显示（StageID）")]
    public string unlockStageID;

    private bool hasProcessedDisappearance = false;
    private bool isFading = false;

    private Collider2D myCollider;
    private SpriteRenderer sr;

    private void Awake()
    {
        myCollider = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(CheckPresence), 0f, 0.5f);
    }

    public void CheckPresence()
    {
        if (StoryManager.Instance == null) return;

        bool finished = !string.IsNullOrEmpty(finishedStageID)
                        && StoryManager.Instance.HasStagePlayed(finishedStageID);

    public void CheckPresence()
    {
        bool isFinished = GlobalManager.Instance.GetWorldState(finishedKey);
        bool isUnlocked = GlobalManager.Instance.GetWorldState(unlockedKey, true);
        Debug.Log($"[Presence] {name} finishedKey={finishedKey} isFinished={isFinished}, unlockedKey={unlockedKey} isUnlocked={isUnlocked}");
        if (isFinished)
        {
            if (!hasProcessedDisappearance && !isFading)
            {
                hasProcessedDisappearance = true;
                StartCoroutine(FadeOutAndDisable());
            }
            return;
        }

        bool visible = unlocked;

        if (myCollider != null) myCollider.enabled = visible;
        if (sr != null) sr.enabled = visible;
    }

    private IEnumerator FadeOutAndDisable()
    {
        isFading = true;

        float duration = 1f;
        float t = 0f;

        Color c = sr.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1, 0, t / duration);
            sr.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }

        if (sr != null) sr.enabled = false;
        if (myCollider != null) myCollider.enabled = false;

        isFading = false;
    }
}