
using UnityEngine;
using System.Collections;

public class PresenceController : MonoBehaviour
{
    [Header("显示/隐藏条件")]

    [Tooltip("完成后隐藏")]
    public string finishedKey;

    [Tooltip("解锁后出现（留空=默认显示）")]
    public string unlockedKey;

    private bool hasProcessedDisappearance = false;
    private bool isFading = false;

    private Collider2D myCollider;
    private SpriteRenderer sr;

    private Color originalColor;

    //========================================================
    // 初始化
    //========================================================

    private void Awake()
    {
        myCollider = GetComponent<Collider2D>();

        sr = GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    private IEnumerator Start()
    {
        // 等待 GlobalManager 初始化
        yield return null;

        if (GlobalManager.Instance == null)
        {
            Debug.LogError($"[Presence] {name} 找不到 GlobalManager");
            yield break;
        }

        GlobalManager.Instance.OnWorldStateChanged += HandleStateChanged;

        // 初始检查
        CheckPresence();
    }

    private void OnDisable()
    {
        if (GlobalManager.Instance != null)
        {
            GlobalManager.Instance.OnWorldStateChanged -= HandleStateChanged;
        }
    }

    //========================================================
    // WorldState变化监听
    //========================================================

    private void HandleStateChanged(string key, bool value)
    {
        if (key == finishedKey || key == unlockedKey)
        {
            CheckPresence();
        }
    }

    //========================================================
    // 核心检查
    //========================================================

    public void CheckPresence()
    {
        if (GlobalManager.Instance == null)
            return;

        //----------------------------------------------------
        // 完成状态
        //----------------------------------------------------

        bool isFinished = false;

        if (!string.IsNullOrEmpty(finishedKey))
        {
            isFinished =
                GlobalManager.Instance.GetWorldState(finishedKey, false);
        }

        //----------------------------------------------------
        // 解锁状态
        //----------------------------------------------------

        bool isUnlocked =
            string.IsNullOrEmpty(unlockedKey)
            || GlobalManager.Instance.GetWorldState(unlockedKey, false);

        Debug.Log(
            $"[Presence] {name} " +
            $"finished={isFinished} ({finishedKey}) " +
            $"unlocked={isUnlocked} ({unlockedKey})"
        );

        //----------------------------------------------------
        // 已完成 -> 隐藏
        //----------------------------------------------------

        if (isFinished)
        {
            if (!hasProcessedDisappearance && !isFading)
            {
                hasProcessedDisappearance = true;

                StartCoroutine(FadeOutAndDisable());
            }

            return;
        }

        //----------------------------------------------------
        // 未完成 -> 正常显示逻辑
        //----------------------------------------------------

        hasProcessedDisappearance = false;

        gameObject.SetActive(true);

        if (sr != null)
        {
            sr.enabled = isUnlocked;

            // 恢复透明度
            sr.color = originalColor;
        }

        if (myCollider != null)
        {
            myCollider.enabled = isUnlocked;
        }
    }

    //========================================================
    // 淡出隐藏
    //========================================================

    private IEnumerator FadeOutAndDisable()
    {
        if (sr == null)
        {
            if (myCollider != null)
                myCollider.enabled = false;

            yield break;
        }

        isFading = true;

        float duration = 1.0f;
        float elapsed = 0f;

        Color startColor = sr.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float alpha =
                Mathf.Lerp(1f, 0f, elapsed / duration);

            sr.color = new Color(
                startColor.r,
                startColor.g,
                startColor.b,
                alpha
            );

            yield return null;
        }

        sr.enabled = false;

        if (myCollider != null)
        {
            myCollider.enabled = false;
        }

        isFading = false;
    }
}

