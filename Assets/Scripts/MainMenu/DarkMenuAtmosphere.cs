using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarkMenuAtmosphere : MonoBehaviour
{
    [Header("Czarne tło")]
    public Image backgroundPanel;
    public Color backgroundColor = new Color(0.02f, 0.02f, 0.03f, 1f);

    [Header("Oczy — losowe czasy i pozycje")]
    public RectTransform eyesContainer;
    public GameObject eyePairPrefab;
    public int maxSimultaneousEyes = 14;
    public int burstSpawnCount = 2;
    public float minSpawnInterval = 0.3f;
    public float maxSpawnInterval = 1.0f;

    [Header("Losowy czas otwierania / stania / zamykania (sekundy)")]
    public Vector2 openDurationRange = new Vector2(0.12f, 0.55f);
    public Vector2 stayDurationRange = new Vector2(0.4f, 2.4f);
    public Vector2 closeDurationRange = new Vector2(0.15f, 0.7f);

    [Header("Wygląd i drganie oczu")]
    public float eyeJitterAmount = 4f;
    public Vector2 eyeScaleRange = new Vector2(0.75f, 1.35f);
    public bool useFullScreenArea = true;

    [Header("Postać")]
    public RectTransform shadowFigure;
    public float figureMoveSpeed = 45f;
    public float figureSwayAmount = 8f;
    public float figureSwaySpeed = 1.6f;
    public float figureMinAlpha = 0.25f;
    public float figureMaxAlpha = 0.65f;
    public Vector2 figurePauseInterval = new Vector2(2f, 5f);

    private readonly List<GameObject> activeEyes = new List<GameObject>();
    private float spawnTimer = 0.1f;

    private int moveDirection = 1;
    private float figureBaseY;
    private CanvasGroup figureCanvasGroup;
    private Image figureImage;

    void Start()
    {
        if (backgroundPanel != null)
        {
            backgroundPanel.color = backgroundColor;
        }

        SetupShadowFigure();
    }

    private void SetupShadowFigure()
    {
        if (shadowFigure == null)
            return;

        shadowFigure.gameObject.SetActive(true);
        figureBaseY = shadowFigure.anchoredPosition.y;

        figureCanvasGroup = shadowFigure.GetComponent<CanvasGroup>();
        if (figureCanvasGroup == null)
            figureCanvasGroup = shadowFigure.gameObject.AddComponent<CanvasGroup>();

        figureCanvasGroup.alpha = figureMaxAlpha;
        figureCanvasGroup.blocksRaycasts = false;

        figureImage = shadowFigure.GetComponent<Image>();
        if (figureImage != null)
        {
            figureImage.raycastTarget = false;
            Color c = figureImage.color;
            c.a = 1f;
            figureImage.color = c;
        }

        StartCoroutine(AnimateShadowFigureRoutine());
    }

    void Update()
    {
        UpdateEyesSpawner();
    }

    private Rect GetSpawnAreaRect()
    {
        if (useFullScreenArea && eyesContainer != null)
        {
            Canvas canvas = eyesContainer.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                RectTransform canvasRect = canvas.GetComponentInParent<RectTransform>();
                if (canvasRect != null)
                    return canvasRect.rect;
            }
        }

        return eyesContainer != null ? eyesContainer.rect : new Rect(-500f, -300f, 1000f, 600f);
    }

    private void UpdateEyesSpawner()
    {
        if (eyePairPrefab == null || eyesContainer == null)
            return;

        activeEyes.RemoveAll(e => e == null);

        spawnTimer -= Time.unscaledDeltaTime;
        if (spawnTimer <= 0f)
        {
            int countToSpawn = Mathf.Min(
                Random.Range(1, Mathf.Max(1, burstSpawnCount) + 1),
                maxSimultaneousEyes - activeEyes.Count
            );

            for (int i = 0; i < countToSpawn; i++)
            {
                StartCoroutine(SpawnAndAnimateEyes());
            }

            spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    private IEnumerator SpawnAndAnimateEyes()
    {
        GameObject eyeObj = Instantiate(eyePairPrefab, eyesContainer);
        activeEyes.Add(eyeObj);

        RectTransform rt = eyeObj.GetComponent<RectTransform>();
        CanvasGroup cg = eyeObj.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = eyeObj.AddComponent<CanvasGroup>();

        Rect area = GetSpawnAreaRect();
        float marginX = Mathf.Min(60f, area.width * 0.06f);
        float marginY = Mathf.Min(60f, area.height * 0.06f);

        Vector2 basePos = new Vector2(
            Random.Range(-area.width * 0.5f + marginX, area.width * 0.5f - marginX),
            Random.Range(-area.height * 0.5f + marginY, area.height * 0.5f - marginY)
        );

        float randomSize = Random.Range(eyeScaleRange.x, eyeScaleRange.y);

        float openDuration = Mathf.Max(0.01f, Random.Range(
            Mathf.Min(openDurationRange.x, openDurationRange.y),
            Mathf.Max(openDurationRange.x, openDurationRange.y)
        ));

        float stayDuration = Mathf.Max(0f, Random.Range(
            Mathf.Min(stayDurationRange.x, stayDurationRange.y),
            Mathf.Max(stayDurationRange.x, stayDurationRange.y)
        ));

        float closeDuration = Mathf.Max(0.01f, Random.Range(
            Mathf.Min(closeDurationRange.x, closeDurationRange.y),
            Mathf.Max(closeDurationRange.x, closeDurationRange.y)
        ));

        rt.anchoredPosition = basePos;
        rt.localScale = new Vector3(randomSize, randomSize * 0.05f, 1f);
        cg.alpha = 0f;

        float t = 0f;
        while (t < openDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / openDuration);
            cg.alpha = p;
            rt.localScale = new Vector3(randomSize, Mathf.Lerp(randomSize * 0.05f, randomSize, p), 1f);
            yield return null;
        }

        cg.alpha = 1f;
        rt.localScale = new Vector3(randomSize, randomSize, 1f);

        float stay = 0f;
        while (stay < stayDuration)
        {
            stay += Time.unscaledDeltaTime;
            float jx = Random.Range(-eyeJitterAmount, eyeJitterAmount);
            float jy = Random.Range(-eyeJitterAmount * 0.5f, eyeJitterAmount * 0.5f);
            rt.anchoredPosition = basePos + new Vector2(jx, jy);
            yield return null;
        }

        float close = 0f;
        while (close < closeDuration)
        {
            close += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(close / closeDuration);
            cg.alpha = 1f - p;
            rt.localScale = new Vector3(randomSize, Mathf.Lerp(randomSize, randomSize * 0.05f, p), 1f);
            yield return null;
        }

        Destroy(eyeObj);
    }

    private IEnumerator AnimateShadowFigureRoutine()
    {
        while (shadowFigure != null)
        {
            Rect area = GetSpawnAreaRect();
            float halfWidth = Mathf.Max(150f, area.width * 0.45f);

            bool fromLeft = Random.value > 0.5f;
            moveDirection = fromLeft ? 1 : -1;

            float startX = fromLeft ? -halfWidth : halfWidth;
            float endX = fromLeft ? halfWidth : -halfWidth;

            Vector3 scale = shadowFigure.localScale;
            scale.x = Mathf.Abs(scale.x) * (fromLeft ? 1f : -1f);
            shadowFigure.localScale = scale;

            shadowFigure.anchoredPosition = new Vector2(startX, figureBaseY);

            while ((fromLeft && shadowFigure.anchoredPosition.x < endX) ||
                   (!fromLeft && shadowFigure.anchoredPosition.x > endX))
            {
                Vector2 pos = shadowFigure.anchoredPosition;
                pos.x += moveDirection * figureMoveSpeed * Time.unscaledDeltaTime;
                pos.y = figureBaseY + Mathf.Sin(Time.unscaledTime * figureSwaySpeed) * figureSwayAmount;
                shadowFigure.anchoredPosition = pos;

                if (figureCanvasGroup != null)
                {
                    float pulse = (Mathf.Sin(Time.unscaledTime * 1.2f) + 1f) * 0.5f;
                    figureCanvasGroup.alpha = Mathf.Lerp(figureMinAlpha, figureMaxAlpha, pulse);
                }

                yield return null;
            }

            if (figureCanvasGroup != null)
                figureCanvasGroup.alpha = 0f;

            float wait = Random.Range(
                Mathf.Min(figurePauseInterval.x, figurePauseInterval.y),
                Mathf.Max(figurePauseInterval.x, figurePauseInterval.y)
            );
            yield return new WaitForSecondsRealtime(wait);
        }
    }
}