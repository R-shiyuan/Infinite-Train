using System.Collections;
using UnityEngine;

public class JarToBeKicked : MonoBehaviour
{
    [Header("Grow")]
    [SerializeField] private float maxScaleMultiplier = 3f;
    [SerializeField] private float secondsToReachMax = 10f;

    [Header("Click")]
    [SerializeField] private float shrinkFactorPerClick = 0.6f;
    [SerializeField] private int clicksToLaunch = 4;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 0.5f;
    [SerializeField] private float jumpDuration = 0.25f;

    [Header("Launch")]
    [SerializeField] private float launchUpwardSpeed = 6f;
    [SerializeField] private float launchRotateSpeed = 720f;
    [SerializeField] private float launchShrinkSpeed = 2.5f;

    private Vector3 originalScale;
    private Vector3 originalLocalPosition;
    private float currentScaleMultiplier = 1f;
    private Coroutine jumpCoroutine;
    private int clickCount;
    private bool hasLaunched;

    public Transform vicBoard;
    private void Awake()
    {
        originalScale = transform.localScale;
        originalLocalPosition = transform.localPosition;

        vicBoard.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (hasLaunched)
        {
            FlyAway();
            return;
        }

        GrowOverTime();
        ApplyScale();
    }

    private void OnMouseDown()
    {
        if (hasLaunched)
            return;

        clickCount++;
        currentScaleMultiplier *= shrinkFactorPerClick;

        if (clickCount >= clicksToLaunch)
        {
            StartLaunch();
            return;
        }


        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
        }

        jumpCoroutine = StartCoroutine(JumpOnce());
    }
    private void StartLaunch()
    {
        hasLaunched = true;

        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
            jumpCoroutine = null;
        }

        transform.localPosition = originalLocalPosition;
    }
    private void FlyAway()
    {
        currentScaleMultiplier = Mathf.Max(0f, currentScaleMultiplier - launchShrinkSpeed * Time.deltaTime);
        ApplyScale();

        transform.Rotate(0f, 0f, launchRotateSpeed * Time.deltaTime);
        transform.localPosition += Vector3.up * launchUpwardSpeed * Time.deltaTime;

        vicBoard.gameObject.SetActive(true);
    }
    private void GrowOverTime()
    {
        if (secondsToReachMax <= 0f)
        {
            currentScaleMultiplier = maxScaleMultiplier;
            return;
        }

        float growSpeed = (maxScaleMultiplier - 1f) / secondsToReachMax;
        currentScaleMultiplier = Mathf.MoveTowards(
            currentScaleMultiplier,
            maxScaleMultiplier,
            growSpeed * Time.deltaTime
        );
    }

    private void ApplyScale()
    {
        transform.localScale = originalScale * currentScaleMultiplier;
    }

    private IEnumerator JumpOnce()
    {
        transform.localPosition = originalLocalPosition;

        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / jumpDuration);

            // Parabolic offset: up first, then back to the start position.
            float heightOffset = 4f * jumpHeight * normalizedTime * (1f - normalizedTime);
            transform.localPosition = originalLocalPosition + Vector3.up * heightOffset;

            yield return null;
        }

        transform.localPosition = originalLocalPosition;
        jumpCoroutine = null;
    }
}