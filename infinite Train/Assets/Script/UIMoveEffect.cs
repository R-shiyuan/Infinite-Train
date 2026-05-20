using UnityEngine;

public class UIMoveEffect : MonoBehaviour
{
    [Header("Move Range")]
    [SerializeField] private float horizontalAmount = 8f;
    [SerializeField] private float verticalAmount = 5f;

    [Header("Motion")]
    [SerializeField] private float speed = 1.2f;
    [SerializeField] private float verticalPhaseOffset = 1.57f;
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private bool resetPositionOnDisable = true;

    private RectTransform rectTransform;
    private Vector2 startAnchoredPosition;
    private Vector3 startLocalPosition;
    private float startTime;

    private void Awake()
    {
        rectTransform = transform as RectTransform;
        CacheStartPosition();
    }

    private void OnEnable()
    {
        CacheStartPosition();
        startTime = GetTime();
    }

    private void Update()
    {
        float elapsed = (GetTime() - startTime) * speed;
        Vector2 offset = new Vector2(
            Mathf.Sin(elapsed) * horizontalAmount,
            Mathf.Sin(elapsed + verticalPhaseOffset) * verticalAmount
        );

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = startAnchoredPosition + offset;
        }
        else
        {
            transform.localPosition = startLocalPosition + (Vector3)offset;
        }
    }

    private void OnDisable()
    {
        if (resetPositionOnDisable)
        {
            ResetPosition();
        }
    }

    public void CacheStartPosition()
    {
        if (rectTransform != null)
        {
            startAnchoredPosition = rectTransform.anchoredPosition;
        }
        else
        {
            startLocalPosition = transform.localPosition;
        }
    }

    public void ResetPosition()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = startAnchoredPosition;
        }
        else
        {
            transform.localPosition = startLocalPosition;
        }
    }

    private float GetTime()
    {
        return useUnscaledTime ? Time.unscaledTime : Time.time;
    }
}
