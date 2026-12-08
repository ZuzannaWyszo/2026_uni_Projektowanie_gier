using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarkMenuAtmosphere : MonoBehaviour
{
    [Header("Czarne tło")]
    public Image backgroundPanel;
    public Color backgroundColor = new Color(0.02f, 0.02f, 0.03f, 1f);

    [Header("Animowane oczy w ciemności")]
    public RectTransform eyesContainer;
    public GameObject eyePairPrefab; 
    public int maxSimultaneousEyes = 3;
    public float minSpawnInterval = 1.6f;
    public float maxSpawnInterval = 3.8f;
    public float eyeOpenDuration = 0.25f;
    public float eyeStayDuration = 1.2f;
    public float eyeCloseDuration = 0.35f;
    public float eyeJitterAmount = 3f;

    [Header("Zarys postaci / sylwetka w ruchu")]
    public RectTransform shadowFigure;
    public float figureMoveSpeed = 28f;
    public float figureSwayAmount = 6f;
    public float figureSwaySpeed = 1.4f;
    public float figureMinAlpha = 0.08f;
    public float figureMaxAlpha = 0.26f;

    private readonly List<GameObject> activeEyes = new List<GameObject>();
    private float spawnTimer = 0.5f;
    private int moveDirection = 1;
    private float figureBaseY;
    private CanvasGroup figureCanvasGroup;

    void Start()
    {
        if (backgroundPanel != null)
        {
            backgroundPanel.color = backgroundColor;
        }

        if (shadowFigure != null)
        {
            figureBaseY = shadowFigure.anchoredPosition.y;
            figureCanvasGroup = shadowFigure.GetComponent<CanvasGroup>();
            if (figureCanvasGroup == null)
                figureCanvasGroup = shadowFigure.gameObject.AddComponent<CanvasGroup>();
        }
    }

    void Update()
    {
        UpdateEyesSpawner();
        UpdateShadowFigure();
    }

    private void UpdateEyesSpawner()
    {
        if (eyePairPrefab == null || eyesContainer == null)
            return;

        activeEyes.RemoveAll(e => e == null);

        spawnTimer -= Time.unscaledDeltaTime;
        if (spawnTimer <= 0f && activeEyes.Count < maxSimultaneousEyes)
        {
            StartCoroutine(SpawnAndAnimateEyes());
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

        Rect rect = eyesContainer.rect;
        float marginX = Mathf.Min(140f, rect.width * 0.2f);
        float marginY = Mathf.Min(120f, rect.height * 0.2f);

        Vector2 basePos = new Vector2(
            Random.Range(-rect.width * 0.5f + marginX, rect.width * 0.5f - marginX),
            Random.Range(-rect.height * 0.5f + marginY, rect.height * 0.5f - marginY)
        );

        rt.anchoredPosition = basePos;
        rt.localScale = new Vector3(1f, 0.05f, 1f);
        cg.alpha = 0f;

        float t = 0f;
        while (t < eyeOpenDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / eyeOpenDuration);
            cg.alpha = p;
            rt.localScale = new Vector3(1f, Mathf.Lerp(0.05f, 1f, p), 1f);
            yield return null;
        }

        cg.alpha = 1f;
        rt.localScale = Vector3.one;

        float stay = 0f;
        while (stay < eyeStayDuration)
        {
            stay += Time.unscaledDeltaTime;
            float jx = Random.Range(-eyeJitterAmount, eyeJitterAmount);
            float jy = Random.Range(-eyeJitterAmount * 0.5f, eyeJitterAmount * 0.5f);
            rt.anchoredPosition = basePos + new Vector2(jx, jy);
            yield return null;
        }

        float close = 0f;
        while (close < eyeCloseDuration)
        {
            close += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(close / eyeCloseDuration);
            cg.alpha = 1f - p;
            rt.localScale = new Vector3(1f, Mathf.Lerp(1f, 0.05f, p), 1f);
            yield return null;
        }

        Destroy(eyeObj);
    }

    private void UpdateShadowFigure()
    {
        if (shadowFigure == null || eyesContainer == null)
            return;

        Rect rect = eyesContainer.rect;
        float halfWidth = Mathf.Max(100f, rect.width * 0.45f);

        Vector2 pos = shadowFigure.anchoredPosition;
        pos.x += moveDirection * figureMoveSpeed * Time.unscaledDeltaTime;

        if (pos.x > halfWidth)
        {
            pos.x = halfWidth;
            moveDirection = -1;
        }
        else if (pos.x < -halfWidth)
        {
            pos.x = -halfWidth;
            moveDirection = 1;
        }

        float sway = Mathf.Sin(Time.unscaledTime * figureSwaySpeed) * figureSwayAmount;
        pos.y = figureBaseY + sway;
        shadowFigure.anchoredPosition = pos;

        if (figureCanvasGroup != null)
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * 0.9f) + 1f) * 0.5f;
            figureCanvasGroup.alpha = Mathf.Lerp(figureMinAlpha, figureMaxAlpha, pulse);
        }
    }
}