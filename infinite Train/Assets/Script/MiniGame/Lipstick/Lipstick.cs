using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Lipstick : MonoBehaviour
{
    [Header("Stamp")]
    [SerializeField] private Color stampColor = new Color(0.78f, 0.02f, 0.08f, 0.98f);
    [SerializeField, Min(0.05f)] private float duration = 0.35f;
    [SerializeField, Min(0.01f)] private float startScale = 0.08f;
    [SerializeField, Min(0.01f)] private float endScale = 1.25f;
    [SerializeField, Range(0f, 1f)] private float endAlpha = 0.75f;
    [SerializeField] private float surfaceZOffset = -0.01f;

    [Header("Shape")]
    [SerializeField, Range(0f, 0.9f)] private float innerHole = 0f;
    [SerializeField, Range(0.1f, 4f)] private float radialPower = 1.1f;
    [SerializeField, Range(0.01f, 0.5f)] private float edgeSoftness = 0.22f;
    [SerializeField, Range(64, 512)] private int textureSize = 256;

    private SpriteRenderer targetRenderer;
    private Texture2D stampTexture;
    private Sprite stampSprite;
    private int clickCounter = 0;

    public Transform VicBoard;

    private void Awake()
    {
        targetRenderer = GetComponent<SpriteRenderer>();
        BuildSprite();

        if (VicBoard != null)
        {
            VicBoard.gameObject.SetActive(false);
        }
    }

    private void OnMouseDown()  
    {
        PlayAtPointer();

        clickCounter++;
        if (clickCounter == 5 && VicBoard != null)
        {
            VicBoard.gameObject.SetActive(true);
        }
    }

    public void PlayAtPointer()
    {
        Camera currentCamera = Camera.main;
        if (currentCamera == null)
        {
            PlayAtWorldPoint(transform.position);
            return;
        }

        Vector3 mousePosition = Input.mousePosition;
        float cameraDistance = Mathf.Abs(transform.position.z - currentCamera.transform.position.z);
        Vector3 worldPoint = currentCamera.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y, cameraDistance));

        PlayAtWorldPoint(worldPoint);
    }

    public void PlayAtWorldPoint(Vector3 worldPoint)
    {
        if (stampSprite == null)
        {
            BuildSprite();
        }

        Vector3 localPoint = transform.InverseTransformPoint(worldPoint);
        localPoint.z = surfaceZOffset;
        StartCoroutine(SpawnStamp(localPoint));
    }

    private IEnumerator SpawnStamp(Vector3 localPoint)
    {
        GameObject stampObject = new GameObject("LipstickStamp");
        stampObject.transform.SetParent(transform, false);
        stampObject.transform.localPosition = localPoint;
        stampObject.transform.localScale = Vector3.one * startScale;

        SpriteRenderer stampRenderer = stampObject.AddComponent<SpriteRenderer>();
        stampRenderer.sprite = stampSprite;
        ApplySorting(stampRenderer);

        Color color = stampColor;
        stampRenderer.color = color;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            stampObject.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, eased);

            color.a = Mathf.Lerp(stampColor.a, endAlpha, t);
            stampRenderer.color = color;

            yield return null;
        }

        stampObject.transform.localScale = Vector3.one * endScale;
        stampRenderer.color = new Color(stampColor.r, stampColor.g, stampColor.b, endAlpha);
    }

    private void ApplySorting(SpriteRenderer stampRenderer)
    {
        if (targetRenderer != null)
        {
            stampRenderer.sortingLayerID = targetRenderer.sortingLayerID;
            stampRenderer.sortingOrder = targetRenderer.sortingOrder + 1;
        }
        else
        {
            stampRenderer.sortingOrder = 1;
        }
    }

    private void BuildSprite()
    {
        CleanupSprite();

        stampTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        stampTexture.filterMode = FilterMode.Bilinear;
        stampTexture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[textureSize * textureSize];
        Vector2 center = new Vector2(textureSize - 1, textureSize - 1) * 0.5f;
        float radius = textureSize * 0.5f;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center) / radius;
                float alpha = EvaluateAlpha(distance);
                pixels[y * textureSize + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        stampTexture.SetPixels(pixels);
        stampTexture.Apply();

        stampSprite = Sprite.Create(
            stampTexture,
            new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f),
            textureSize);
    }

    private float EvaluateAlpha(float distance)
    {
        if (distance >= 1f)
        {
            return 0f;
        }

        float alpha = Mathf.Pow(1f - distance, radialPower);
        float outerFade = 1f - Mathf.SmoothStep(1f - edgeSoftness, 1f, distance);
        alpha *= outerFade;

        if (innerHole > 0f)
        {
            float innerFade = Mathf.SmoothStep(innerHole, innerHole + edgeSoftness, distance);
            alpha *= innerFade;
        }

        return Mathf.Clamp01(alpha);
    }

    private void OnDestroy()
    {
        CleanupSprite();
    }

    private void CleanupSprite()
    {
        if (stampSprite != null)
        {
            Destroy(stampSprite);
            stampSprite = null;
        }

        if (stampTexture != null)
        {
            Destroy(stampTexture);
            stampTexture = null;
        }
    }
}
