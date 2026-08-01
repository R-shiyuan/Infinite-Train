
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
    private SpriteRenderer[] spriteRenderers;

    private Color[] originalColors;

    //========================================================
    // 初始化
    //========================================================

    private void Awake()
    {
        myCollider = GetComponent<Collider2D>();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        originalColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }

        if (!string.IsNullOrEmpty(unlockedKey))
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                spriteRenderers[i].enabled = false;
            }

            if (myCollider != null)
            {
                myCollider.enabled = false;
            }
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
        CheckPresence(false);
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
            CheckPresence(true);
        }
    }

    //========================================================
    // 核心检查
    //========================================================

    public void CheckPresence()
    {
        CheckPresence(true);
    }

    private void CheckPresence(bool allowFade)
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
            if (!allowFade)
            {
                HideImmediately();
                hasProcessedDisappearance = true;
                return;
            }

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

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].enabled = isUnlocked;

            // Restore original colors
            spriteRenderers[i].color = originalColors[i];
        }

        if (myCollider != null)
        {
            myCollider.enabled = isUnlocked;
        }
    }

    //========================================================
    // 淡出隐藏
    //========================================================

    private void HideImmediately()
    {
        if (spriteRenderers != null)
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                Color color = spriteRenderers[i].color;
                spriteRenderers[i].color = new Color(color.r, color.g, color.b, 0f);
                spriteRenderers[i].enabled = false;
            }
        }

        if (myCollider != null)
        {
            myCollider.enabled = false;
        }
    }

    private IEnumerator FadeOutAndDisable()
    {
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            if (myCollider != null)
                myCollider.enabled = false;

            yield break;
        }

        isFading = true;

        float duration = 1.0f;
        float elapsed = 0f;

        Color[] startColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            startColors[i] = spriteRenderers[i].color;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float alpha =
                Mathf.Lerp(1f, 0f, elapsed / duration);

            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                Color startColor = startColors[i];

                spriteRenderers[i].color = new Color(
                    startColor.r,
                    startColor.g,
                    startColor.b,
                    alpha
                );
            }

            yield return null;
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            spriteRenderer.enabled = false;
        }

        if (myCollider != null)
        {
            myCollider.enabled = false;
        }

        isFading = false;
    }
}

