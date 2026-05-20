using NodeCanvas.DialogueTrees;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CinemaTransitionManager : MonoBehaviour
{
    public static CinemaTransitionManager Instance;

    [Header("动画参数")]
    public float pushDuration = 1.2f;
    public float finalOrthoSize = 2.5f;
    public Vector3 cameraOffset = new Vector3(0, 0, -2f);
    [Range(0, 1)] public float maskAlpha = 0.8f;
    public AnimationCurve eleganceCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("荧幕最终尺寸（屏幕宽度的比例）")]
    [Range(0.3f, 1f)] public float targetScreenWidthRatio = 0.7f;
    public float targetAspect = 16f / 9f;

    private Camera mainCamera;
    private CameraFollow cameraFollow;
    private Vector3 originalCamPos;
    private float originalCamSize;
    private Canvas maskCanvas;
    private Image fullscreenMask;
    private Canvas screenCanvas;
    private Image windowScreen;
    private bool isPlaying = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
            cameraFollow = mainCamera.GetComponent<CameraFollow>();
    }

    private void EnsureCamera()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (cameraFollow == null && mainCamera != null)
            cameraFollow = mainCamera.GetComponent<CameraFollow>();
    }

    public void Play(Transform window, Sprite targetSprite, DialogueTreeController dc)
    {
        Play(window, targetSprite, () => dc?.StartDialogue());
    }

    public void Play(Transform window, Sprite targetSprite, System.Action onReady)
    {
        // 如果上一次动画尚未结束，强制终止并清理
        if (isPlaying)
        {
            Debug.LogWarning("CinemaTransitionManager: 上一次动画尚未结束，强制结束并清理");
            StopAllCoroutines();          // 停止所有正在运行的协程
            if (cameraFollow != null) cameraFollow.enabled = true;
            if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
            CleanupUI();
            isPlaying = false;
        }

        // 启动新动画
        StartCoroutine(PlayCoroutine(window, targetSprite, onReady));
    }

    private IEnumerator PlayCoroutine(Transform window, Sprite targetSprite, System.Action onReady)
    {
        EnsureCamera();
        if (mainCamera == null)
        {
            Debug.LogError("找不到主摄像机");
            onReady?.Invoke();
            yield break;
        }

        isPlaying = true;
        Debug.Log("车窗动画开始");

        originalCamPos = mainCamera.transform.position;
        originalCamSize = mainCamera.orthographicSize;
        if (cameraFollow != null) cameraFollow.enabled = false;
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(false);

        CreateMaskCanvas();
        CreateScreenCanvas();

        windowScreen.sprite = targetSprite;
        windowScreen.color = new Color(1, 1, 1, 0);

        Rect startRect = GetWindowScreenRect(window);
        float targetWidth = Screen.width * targetScreenWidthRatio;
        float targetHeight = targetWidth / targetAspect;
        Rect targetRect = new Rect(
            (Screen.width - targetWidth) / 2f,
            (Screen.height - targetHeight) / 2f,
            targetWidth, targetHeight
        );

        Vector3 targetCamPos = window.position + cameraOffset;
        float targetCamSize = finalOrthoSize;

        float elapsed = 0f;
        while (elapsed < pushDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / pushDuration;
            float smoothT = eleganceCurve.Evaluate(t);

            if (mainCamera != null)
            {
                mainCamera.transform.position = Vector3.Lerp(originalCamPos, targetCamPos, smoothT);
                mainCamera.orthographicSize = Mathf.Lerp(originalCamSize, targetCamSize, smoothT);
            }

            if (fullscreenMask != null)
            {
                Color c = fullscreenMask.color;
                c.a = Mathf.Lerp(0, maskAlpha, smoothT);
                fullscreenMask.color = c;
            }

            float curX = Mathf.Lerp(startRect.x, targetRect.x, smoothT);
            float curY = Mathf.Lerp(startRect.y, targetRect.y, smoothT);
            float curW = Mathf.Lerp(startRect.width, targetRect.width, smoothT);
            float curH = Mathf.Lerp(startRect.height, targetRect.height, smoothT);
            SetWindowScreenRect(new Rect(curX, curY, curW, curH));

            if (windowScreen != null)
            {
                Color c = windowScreen.color;
                c.a = Mathf.Lerp(0, 1, smoothT);
                windowScreen.color = c;
            }
            yield return null;
        }

        if (mainCamera != null)
        {
            mainCamera.transform.position = targetCamPos;
            mainCamera.orthographicSize = targetCamSize;
        }
        SetWindowScreenRect(targetRect);
        if (fullscreenMask != null) fullscreenMask.color = new Color(0, 0, 0, maskAlpha);
        if (windowScreen != null) windowScreen.color = Color.white;

        Debug.Log("车窗动画完成，启动对话");
        onReady?.Invoke();
        // 注意：不重置 isPlaying，等待 End() 调用
    }

    public void End()
    {
        if (!isPlaying)
        {
            // 如果标志为 false 但 UI 还在，强制清理
            if (fullscreenMask != null || windowScreen != null)
            {
                Debug.LogWarning("End: isPlaying false 但 UI 残留，强制清理");
                CleanupUI();
            }
            if (cameraFollow != null) cameraFollow.enabled = true;
            if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
            return;
        }
        StartCoroutine(ExitCoroutine());
    }

    private IEnumerator ExitCoroutine()
    {
        Vector3 startCamPos = mainCamera != null ? mainCamera.transform.position : originalCamPos;
        float startCamSize = mainCamera != null ? mainCamera.orthographicSize : originalCamSize;
        float startMaskAlpha = fullscreenMask != null ? fullscreenMask.color.a : 0;
        float startScreenAlpha = windowScreen != null ? windowScreen.color.a : 0;

        float elapsed = 0f;
        while (elapsed < pushDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / pushDuration;
            float smoothT = eleganceCurve.Evaluate(t);

            if (mainCamera != null)
            {
                mainCamera.transform.position = Vector3.Lerp(startCamPos, originalCamPos, smoothT);
                mainCamera.orthographicSize = Mathf.Lerp(startCamSize, originalCamSize, smoothT);
            }

            if (fullscreenMask != null)
            {
                Color c = fullscreenMask.color;
                c.a = Mathf.Lerp(startMaskAlpha, 0, smoothT);
                fullscreenMask.color = c;
            }
            if (windowScreen != null)
            {
                Color c = windowScreen.color;
                c.a = Mathf.Lerp(startScreenAlpha, 0, smoothT);
                windowScreen.color = c;
            }
            yield return null;
        }

        if (cameraFollow != null) cameraFollow.enabled = true;
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
        CleanupUI();
        isPlaying = false;
        Debug.Log("反向动画完成，已解锁玩家移动");
    }

    private void CreateMaskCanvas()
    {
        if (maskCanvas != null) return;
        GameObject go = new GameObject("MaskCanvas");
        maskCanvas = go.AddComponent<Canvas>();
        maskCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        maskCanvas.sortingOrder = 100;

        GameObject maskImg = new GameObject("FullscreenMask");
        maskImg.transform.SetParent(go.transform, false);
        fullscreenMask = maskImg.AddComponent<Image>();
        fullscreenMask.color = Color.clear;
        fullscreenMask.raycastTarget = false;

        RectTransform rt = fullscreenMask.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void CreateScreenCanvas()
    {
        if (screenCanvas != null) return;
        GameObject go = new GameObject("ScreenCanvas");
        screenCanvas = go.AddComponent<Canvas>();
        screenCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        screenCanvas.sortingOrder = 200;

        GameObject screenImg = new GameObject("WindowScreen");
        screenImg.transform.SetParent(go.transform, false);
        windowScreen = screenImg.AddComponent<Image>();
        windowScreen.raycastTarget = false;
        windowScreen.color = Color.clear;
        windowScreen.preserveAspect = false;
    }

    private Rect GetWindowScreenRect(Transform window)
    {
        if (window == null) return new Rect(0, 0, 0, 0);
        Bounds bounds;
        BoxCollider2D box = window.GetComponent<BoxCollider2D>();
        SpriteRenderer sr = window.GetComponent<SpriteRenderer>();
        if (box != null) bounds = box.bounds;
        else if (sr != null) bounds = sr.bounds;
        else return new Rect(0, 0, 0, 0);

        Vector3[] corners = new Vector3[4];
        corners[0] = new Vector3(bounds.min.x, bounds.min.y, 0);
        corners[1] = new Vector3(bounds.max.x, bounds.min.y, 0);
        corners[2] = new Vector3(bounds.max.x, bounds.max.y, 0);
        corners[3] = new Vector3(bounds.min.x, bounds.max.y, 0);

        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        foreach (var c in corners)
        {
            Vector2 sp = mainCamera.WorldToScreenPoint(c);
            min = Vector2.Min(min, sp);
            max = Vector2.Max(max, sp);
        }
        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }

    private void SetWindowScreenRect(Rect rect)
    {
        if (windowScreen == null) return;
        RectTransform rt = windowScreen.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = Vector2.zero;
        rt.anchoredPosition = new Vector2(rect.x, rect.y);
        rt.sizeDelta = new Vector2(rect.width, rect.height);
    }

    private void CleanupUI()
    {
        if (maskCanvas != null) Destroy(maskCanvas.gameObject);
        if (screenCanvas != null) Destroy(screenCanvas.gameObject);
        maskCanvas = null;
        screenCanvas = null;
        fullscreenMask = null;
        windowScreen = null;
    }
}