using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseExitPromptUI : MonoBehaviour
{
    public static PauseExitPromptUI Instance { get; private set; }

    public string menuSceneName = "Menu";
    public string preferredCanvasName = "UI_Canvas_StarterAssetsInputs";
    public bool isPolish = true;
    public bool pauseTimeWhenOpen = true;

    private static float lastSaveRealtime = -1f;

    private GameObject panelRoot;
    private TextMeshProUGUI bodyText;
    private TextMeshProUGUI yesButtonText;
    private TextMeshProUGUI noButtonText;

    private bool isOpen;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private StarterAssetsInputs starterInputs;
    private FirstPersonController fpsController;
    private GameSessionConfig subscribedConfig;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadLanguageSetting();
        EnsureUIExists();
        SetPanelOpen(false, restoreState: false);
    }

    void OnEnable()
    {
        TrySubscribeConfig();
        LoadLanguageSetting();
        UpdatePromptText();
    }

    void OnDisable()
    {
        UnsubscribeConfig();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        UnsubscribeConfig();

        if (pauseTimeWhenOpen)
        {
            Time.timeScale = 1f;
        }
    }

    void Update()
    {
        if (subscribedConfig != GameSessionConfig.Instance)
        {
            UnsubscribeConfig();
            TrySubscribeConfig();
        }

        bool pressedEsc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (pressedEsc)
        {
            SetPanelOpen(!isOpen, restoreState: true);
            return;
        }

        if (!isOpen)
            return;

        LoadLanguageSetting();
        UpdatePromptText();

        if (Keyboard.current != null)
        {
            if (Keyboard.current.yKey.wasPressedThisFrame)
            {
                ConfirmExitToMenu();
            }
            else if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                CancelAndResume();
            }
        }
    }

    public static void NotifyGameSaved()
    {
        lastSaveRealtime = Time.unscaledTime;
    }

    public static void SetLanguage(bool polish)
    {
        if (Instance != null)
        {
            Instance.isPolish = polish;
            Instance.UpdatePromptText();
        }
    }

    public void ConfirmExitToMenu()
    {
        Time.timeScale = 1f;
        isOpen = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(menuSceneName);
    }

    public void CancelAndResume()
    {
        SetPanelOpen(false, restoreState: true);
    }

    private void TrySubscribeConfig()
    {
        if (GameSessionConfig.Instance != null && subscribedConfig != GameSessionConfig.Instance)
        {
            subscribedConfig = GameSessionConfig.Instance;
            subscribedConfig.OnLanguageChanged += HandleConfigLanguageChanged;
        }
    }

    private void UnsubscribeConfig()
    {
        if (subscribedConfig != null)
        {
            subscribedConfig.OnLanguageChanged -= HandleConfigLanguageChanged;
            subscribedConfig = null;
        }
    }

    private void HandleConfigLanguageChanged()
    {
        LoadLanguageSetting();
        UpdatePromptText();
    }

    private void SetPanelOpen(bool open, bool restoreState)
    {
        isOpen = open;
        EnsureUIExists();

        if (panelRoot != null)
        {
            panelRoot.transform.SetAsLastSibling();
            panelRoot.SetActive(open);
        }

        if (starterInputs == null)
            starterInputs = FindFirstObjectByType<StarterAssetsInputs>();
        if (fpsController == null)
            fpsController = FindFirstObjectByType<FirstPersonController>();

        if (open)
        {
            LoadLanguageSetting();
            UpdatePromptText();

            previousCursorLock = Cursor.lockState;
            previousCursorVisible = Cursor.visible;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (starterInputs != null)
            {
                starterInputs.cursorInputForLook = false;
                starterInputs.look = Vector2.zero;
                starterInputs.move = Vector2.zero;
            }

            if (fpsController != null)
                fpsController.enabled = false;

            if (pauseTimeWhenOpen)
                Time.timeScale = 0f;
        }
        else if (restoreState)
        {
            if (pauseTimeWhenOpen)
                Time.timeScale = 1f;

            if (fpsController != null)
                fpsController.enabled = true;

            if (starterInputs != null)
                starterInputs.cursorInputForLook = true;

            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
        }
    }

    private void LoadLanguageSetting()
    {
        if (GameSessionConfig.Instance != null)
        {
            isPolish = GameSessionConfig.Instance.currentLanguage == GameLanguage.Polish;
            return;
        }

        GameLanguage savedLang = (GameLanguage)PlayerPrefs.GetInt("GameLanguage", (int)GameLanguage.Polish);
        isPolish = savedLang == GameLanguage.Polish;
    }

    private void UpdatePromptText()
    {
        if (bodyText == null)
            return;

        string saveInfo;
        if (lastSaveRealtime < 0f)
        {
            saveInfo = isPolish
                ? "Ostatni zapis: brak zapisu w tej sesji."
                : "Last save: no save in this session.";
        }
        else
        {
            int minutes = Mathf.FloorToInt((Time.unscaledTime - lastSaveRealtime) / 60f);
            if (isPolish)
            {
                saveInfo = minutes <= 0
                    ? "Ostatni zapis: mniej niz minute temu."
                    : $"Ostatni zapis: {minutes} min temu.";
            }
            else
            {
                saveInfo = minutes <= 0
                    ? "Last save: less than a minute ago."
                    : $"Last save: {minutes} min ago.";
            }
        }

        if (isPolish)
        {
            bodyText.text =
                "<b>Czy na pewno chcesz wyjsc do menu?</b>\n" +
                "<size=82%>Niezapisany postep od ostatniego punktu kontrolnego zostanie utracony.</size>\n\n" +
                $"<color=#FFA500>{saveInfo}</color>\n\n" +
                "Nacisnij <b>[Y]</b> aby wyjsc lub <b>[N]</b> aby wrocic do gry.";

            if (yesButtonText != null) yesButtonText.text = "Tak [Y]";
            if (noButtonText != null) noButtonText.text = "Nie [N]";
        }
        else
        {
            bodyText.text =
                "<b>Are you sure you want to exit to the menu?</b>\n" +
                "<size=82%>Any unsaved progress since your last checkpoint will be lost.</size>\n\n" +
                $"<color=#FFA500>{saveInfo}</color>\n\n" +
                "Press <b>[Y]</b> to exit or <b>[N]</b> to return to the game.";

            if (yesButtonText != null) yesButtonText.text = "Yes [Y]";
            if (noButtonText != null) noButtonText.text = "No [N]";
        }
    }

    private void EnsureUIExists()
    {
        if (panelRoot != null && bodyText != null)
            return;

        Canvas targetCanvas = FindTargetCanvas();
        if (targetCanvas == null)
            return;

        Transform existing = targetCanvas.transform.Find("ExitConfirmPanel_Auto");
        if (existing != null)
        {
            panelRoot = existing.gameObject;
            bodyText = existing.Find("Window/BodyText")?.GetComponent<TextMeshProUGUI>();
            yesButtonText = existing.Find("Window/YesButton/Label")?.GetComponent<TextMeshProUGUI>();
            noButtonText = existing.Find("Window/NoButton/Label")?.GetComponent<TextMeshProUGUI>();
            return;
        }

        GameObject overlay = new GameObject("ExitConfirmPanel_Auto", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(targetCanvas.transform, false);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImg = overlay.GetComponent<Image>();
        overlayImg.color = new Color(0f, 0f, 0f, 0.72f);

        GameObject window = new GameObject("Window", typeof(RectTransform), typeof(Image));
        window.transform.SetParent(overlay.transform, false);
        RectTransform winRect = window.GetComponent<RectTransform>();
        winRect.anchorMin = new Vector2(0.5f, 0.5f);
        winRect.anchorMax = new Vector2(0.5f, 0.5f);
        winRect.pivot = new Vector2(0.5f, 0.5f);
        winRect.sizeDelta = new Vector2(620f, 300f);

        Image winImg = window.GetComponent<Image>();
        winImg.color = new Color(0.11f, 0.12f, 0.15f, 0.96f);

        GameObject textObj = new GameObject("BodyText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(window.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.08f, 0.28f);
        textRect.anchorMax = new Vector2(0.92f, 0.92f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        bodyText = textObj.GetComponent<TextMeshProUGUI>();
        bodyText.alignment = TextAlignmentOptions.Center;
        bodyText.fontSize = 24f;
        bodyText.color = Color.white;
        bodyText.textWrappingMode = TextWrappingModes.Normal;

        yesButtonText = CreateButton(window.transform, "YesButton", new Vector2(-130f, -95f), new Color(0.75f, 0.22f, 0.22f, 1f), ConfirmExitToMenu);
        noButtonText = CreateButton(window.transform, "NoButton", new Vector2(130f, -95f), new Color(0.24f, 0.28f, 0.34f, 1f), CancelAndResume);

        panelRoot = overlay;
        UpdatePromptText();
    }

    private TextMeshProUGUI CreateButton(Transform parent, string name, Vector2 pos, Color bgColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(200f, 52f);

        Image img = btnObj.GetComponent<Image>();
        img.color = bgColor;

        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject labelObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObj.transform.SetParent(btnObj.transform, false);
        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = labelObj.GetComponent<TextMeshProUGUI>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 22f;
        tmp.color = Color.white;
        return tmp;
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
}