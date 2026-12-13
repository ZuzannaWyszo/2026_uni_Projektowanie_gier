using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SaveTVHoverIcon : MonoBehaviour
{
    public float hoverRange = 4.5f;
    public GameObject saveIconUI;
    public string preferredSaveIconName = "SaveIcon";
    public string preferredCanvasName = "UI_Canvas_StarterAssetsInputs";

    [Header("Kolko zapisu (prawy gorny rog)")]
    public bool autoGenerateSpinnerInTopRight = true;
    public Vector2 topRightOffset = new Vector2(-56f, -56f);
    public float spinnerSize = 84f;
    public float spinnerSpeed = 360f;
    public Color spinnerColor = new Color(1f, 0.55f, 0f, 1f);
    public float savingDisplayDuration = 1.2f;
    public bool triggerSpinnerOnSaveKeys = true;

    private static GameObject sharedSaveIconUI;
    private static GameObject sharedSpinnerRootUI;
    private static RectTransform sharedSpinnerRect;
    private static Image sharedSpinnerImage;
    private static Sprite generatedSpinnerSprite;
    private static SpinnerTicker sharedTicker;

    private static bool anyTVShowingIcon;

    private Transform playerTransform;
    private Camera playerCamera;

    private class SpinnerTicker : MonoBehaviour
    {
        public RectTransform ringRect;
        public GameObject rootObject;
        public float speed = 360f;
        public float hideAtRealtime;
        public bool activeSaving;

        public void StartSaving(float duration, float spinSpeed)
        {
            speed = spinSpeed;
            hideAtRealtime = Time.unscaledTime + Mathf.Max(0.1f, duration);
            activeSaving = true;

            if (rootObject != null)
            {
                rootObject.transform.SetAsLastSibling();
                rootObject.SetActive(true);
            }
        }

        public void StopSaving()
        {
            activeSaving = false;
            if (rootObject != null)
            {
                rootObject.SetActive(false);
            }
        }

        void Update()
        {
            if (!activeSaving)
                return;

            if (rootObject == null || ringRect == null)
            {
                activeSaving = false;
                return;
            }

            if (Time.unscaledTime >= hideAtRealtime)
            {
                StopSaving();
                return;
            }

            if (!rootObject.activeSelf)
            {
                rootObject.transform.SetAsLastSibling();
                rootObject.SetActive(true);
            }

            ringRect.Rotate(0f, 0f, -speed * Time.unscaledDeltaTime);
        }
    }

    void Start()
    {
        RefreshReferences();
        EnsureSaveIconConnected();

        if (saveIconUI != null)
        {
            saveIconUI.SetActive(false);
        }

        if (autoGenerateSpinnerInTopRight)
        {
            EnsureTopRightSpinnerGenerated();
            if (sharedSpinnerRootUI != null && (sharedTicker == null || !sharedTicker.activeSaving))
            {
                sharedSpinnerRootUI.SetActive(false);
            }
        }
    }

    void OnDisable()
    {
        anyTVShowingIcon = false;
        if (saveIconUI != null)
        {
            saveIconUI.SetActive(false);
        }
    }

    void OnDestroy()
    {
        anyTVShowingIcon = false;
        if (sharedSaveIconUI != null && saveIconUI == sharedSaveIconUI)
        {
            sharedSaveIconUI = null;
        }
        if (saveIconUI != null)
        {
            saveIconUI.SetActive(false);
        }
    }

    void Update()
    {
        try
        {
            RefreshReferences();
            EnsureSaveIconConnected();

            bool aimedAtThis = IsInRange() && IsAimedAtThisObject();

            if (aimedAtThis)
            {
                anyTVShowingIcon = true;
                if (saveIconUI != null && !saveIconUI.activeSelf)
                {
                    saveIconUI.SetActive(true);
                }

                if (triggerSpinnerOnSaveKeys)
                {
                    bool pressedSaveKey =
                        (Keyboard.current != null && (Keyboard.current.pKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame)) ||
                        (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

                    if (pressedSaveKey)
                    {
                        ShowSavingSpinner(savingDisplayDuration);
                    }
                }
            }
            else if (!anyTVShowingIcon)
            {
                if (saveIconUI != null && saveIconUI.activeSelf)
                {
                    saveIconUI.SetActive(false);
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"SaveTVHoverIcon Update warning: {ex.Message}");
        }
    }

    void LateUpdate()
    {
        anyTVShowingIcon = false;
    }

    public void ShowSavingSpinner(float? customDuration = null)
    {
        if (!autoGenerateSpinnerInTopRight)
            return;

        EnsureTopRightSpinnerGenerated();

        if (sharedSpinnerImage != null)
        {
            sharedSpinnerImage.color = spinnerColor;
        }

        float duration = customDuration ?? savingDisplayDuration;
        if (sharedTicker != null)
        {
            sharedTicker.StartSaving(duration, spinnerSpeed);
        }
    }

    public static void ShowSavingSpinnerAny(float duration = 1.2f)
    {
        if (sharedSpinnerRootUI == null || sharedTicker == null)
        {
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            Canvas target = canvases.Length > 0 ? canvases[0] : null;
            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i].name == "UI_Canvas_StarterAssetsInputs")
                {
                    target = canvases[i];
                    break;
                }
            }

            if (target != null)
            {
                CreateSpinnerInCanvas(target, new Vector2(-56f, -56f), 84f, new Color(1f, 0.55f, 0f, 1f));
            }
        }

        if (sharedSpinnerImage != null)
        {
            sharedSpinnerImage.color = new Color(1f, 0.55f, 0f, 1f);
        }

        if (sharedTicker != null)
        {
            sharedTicker.StartSaving(duration, 360f);
        }
    }

    public static void HideSavingSpinner()
    {
        if (sharedTicker != null)
        {
            sharedTicker.StopSaving();
        }
        else if (sharedSpinnerRootUI != null)
        {
            sharedSpinnerRootUI.SetActive(false);
        }
    }

    private void EnsureSaveIconConnected()
    {
        if (saveIconUI != null)
        {
            sharedSaveIconUI = saveIconUI;
            return;
        }

        if (sharedSaveIconUI != null)
        {
            saveIconUI = sharedSaveIconUI;
            return;
        }

        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for (int c = 0; c < canvases.Length; c++)
        {
            Transform[] children = canvases[c].GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].name == preferredSaveIconName)
                {
                    saveIconUI = children[i].gameObject;
                    sharedSaveIconUI = saveIconUI;
                    return;
                }
            }
        }

        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        for (int i = 0; i < allTransforms.Length; i++)
        {
            Transform t = allTransforms[i];
            if (t == null || !t.gameObject.scene.IsValid())
                continue;

            if (t.name == preferredSaveIconName)
            {
                saveIconUI = t.gameObject;
                sharedSaveIconUI = saveIconUI;
                return;
            }
        }
    }

    private void EnsureTopRightSpinnerGenerated()
    {
        if (sharedSpinnerRootUI != null && sharedSpinnerRect != null && sharedSpinnerImage != null && sharedTicker != null)
        {
            sharedSpinnerImage.color = spinnerColor;
            sharedTicker.speed = spinnerSpeed;
            return;
        }

        Canvas targetCanvas = FindTargetCanvas();
        if (targetCanvas == null)
            return;

        Transform existing = targetCanvas.transform.Find("SavingSpinner_Auto");
        if (existing != null)
        {
            sharedSpinnerRootUI = existing.gameObject;
            sharedTicker = sharedSpinnerRootUI.GetComponent<SpinnerTicker>();
            if (sharedTicker == null)
                sharedTicker = sharedSpinnerRootUI.AddComponent<SpinnerTicker>();

            Transform ring = existing.Find("SpinnerRing");
            if (ring != null)
            {
                sharedSpinnerRect = ring.GetComponent<RectTransform>();
                sharedSpinnerImage = ring.GetComponent<Image>();
                if (sharedSpinnerImage != null)
                    sharedSpinnerImage.color = spinnerColor;
            }

            sharedTicker.rootObject = sharedSpinnerRootUI;
            sharedTicker.ringRect = sharedSpinnerRect;
            sharedTicker.speed = spinnerSpeed;
            return;
        }

        CreateSpinnerInCanvas(targetCanvas, topRightOffset, spinnerSize, spinnerColor);
        if (sharedSpinnerRootUI != null)
            sharedSpinnerRootUI.SetActive(false);
    }

    private static void CreateSpinnerInCanvas(Canvas targetCanvas, Vector2 offset, float sizePx, Color color)
    {
        GameObject rootObj = new GameObject("SavingSpinner_Auto", typeof(RectTransform), typeof(SpinnerTicker));
        rootObj.transform.SetParent(targetCanvas.transform, false);
        rootObj.transform.SetAsLastSibling();

        RectTransform rootRect = rootObj.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(1f, 1f);
        rootRect.anchorMax = new Vector2(1f, 1f);
        rootRect.pivot = new Vector2(1f, 1f);
        rootRect.anchoredPosition = offset;
        rootRect.sizeDelta = new Vector2(sizePx, sizePx);

        GameObject ringObj = new GameObject("SpinnerRing", typeof(RectTransform), typeof(Image));
        ringObj.transform.SetParent(rootObj.transform, false);

        RectTransform ringRect = ringObj.GetComponent<RectTransform>();
        ringRect.anchorMin = new Vector2(0.5f, 0.5f);
        ringRect.anchorMax = new Vector2(0.5f, 0.5f);
        ringRect.pivot = new Vector2(0.5f, 0.5f);
        ringRect.anchoredPosition = Vector2.zero;
        ringRect.sizeDelta = new Vector2(sizePx, sizePx);

        Image img = ringObj.GetComponent<Image>();
        img.sprite = GetOrCreateSpinnerSprite();
        img.color = color;
        img.raycastTarget = false;

        SpinnerTicker ticker = rootObj.GetComponent<SpinnerTicker>();
        ticker.rootObject = rootObj;
        ticker.ringRect = ringRect;

        sharedSpinnerRootUI = rootObj;
        sharedSpinnerRect = ringRect;
        sharedSpinnerImage = img;
        sharedTicker = ticker;
    }

    private Canvas FindTargetCanvas()
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            if (!string.IsNullOrEmpty(preferredCanvasName) && canvases[i].name == preferredCanvasName)
                return canvases[i];
        }
        return canvases.Length > 0 ? canvases[0] : null;
    }

    private static Sprite GetOrCreateSpinnerSprite()
    {
        if (generatedSpinnerSprite != null)
            return generatedSpinnerSprite;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float outerRadius = half - 6f;
        float innerRadius = outerRadius - 14f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - half + 0.5f;
                float dy = y - half + 0.5f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= outerRadius && dist >= innerRadius)
                {
                    float angle = Mathf.Atan2(dy, dx);
                    if (angle < 0f) angle += Mathf.PI * 2f;
                    float t = angle / (Mathf.PI * 2f);
                    float alpha = Mathf.Clamp01(0.2f + t * 0.8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        generatedSpinnerSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return generatedSpinnerSprite;
    }

    private void RefreshReferences()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (playerCamera == null || !playerCamera.isActiveAndEnabled)
        {
            playerCamera = Camera.main;
        }
    }

    private bool IsInRange()
    {
        if (playerTransform != null)
        {
            Vector3 a = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
            Vector3 b = new Vector3(transform.position.x, 0f, transform.position.z);
            if (Vector3.Distance(a, b) <= hoverRange)
                return true;
        }

        if (playerCamera != null)
        {
            if (Vector3.Distance(playerCamera.transform.position, transform.position) <= hoverRange + 1.0f)
                return true;
        }

        return false;
    }

    private bool IsAimedAtThisObject()
    {
        if (playerCamera == null)
            return false;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, hoverRange + 1.5f, ~0, QueryTriggerInteraction.Collide);

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTransform = hits[i].transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform) || transform.IsChildOf(hitTransform))
            {
                return true;
            }
        }

        return false;
    }
}