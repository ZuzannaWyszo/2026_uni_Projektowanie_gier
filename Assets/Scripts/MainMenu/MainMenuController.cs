using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Nazwa sceny z grą")]
    public string gameplaySceneName = "MainScene";

    [Header("Panele UI")]
    public GameObject mainButtonsPanel;
    public GameObject difficultyPanel;
    public GameObject optionsPanel;
    public GameObject controlPanel;
    public GameObject noSaveMessageObject;
    public Toggle fullscreenToggle;

    [Header("Poziom trudności (liczba pokoi)")]
    public int easyRooms = 7;
    public int normalRooms = 11;
    public int hardRooms = 25;
    public TMP_Text selectedRoomsLabel;

    [Header("Przyciski trudności i kolory")]
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Color easyColor = new Color(0.22f, 0.72f, 0.35f, 1f);
    public Color mediumColor = new Color(0.95f, 0.58f, 0.15f, 1f);
    public Color hardColor = new Color(0.85f, 0.22f, 0.22f, 1f);
    public Color unselectedColor = Color.white;

    [Header("Język")]
    public TMP_Dropdown languageDropdown;

    private int currentDifficultyIndex = 1;

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Start()
    {
        if (GameSessionConfig.Instance == null)
        {
            GameObject configObj = new GameObject("GameSessionConfig");
            configObj.AddComponent<GameSessionConfig>();
        }

        int rooms = GameSessionConfig.Instance.startingRoomsCount;
        if (rooms <= easyRooms) currentDifficultyIndex = 0;
        else if (rooms >= hardRooms) currentDifficultyIndex = 2;
        else currentDifficultyIndex = 1;

        GameSessionConfig.Instance.SetDifficulty((GameDifficulty)currentDifficultyIndex);

        ShowMainPanel();
        SetupLanguageUI();
        ApplySavedFullscreen();
        ApplyDifficultyVisuals();
        RefreshAllLocalizedTexts();
    }

    public void OnStartClicked()
    {
        if (noSaveMessageObject != null) noSaveMessageObject.SetActive(false);
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (controlPanel != null) controlPanel.SetActive(false);

        ApplyDifficultyVisuals();
        RefreshAllLocalizedTexts();
    }
public void ApplySavedFullscreen()
{
    bool savedFullscreen = PlayerPrefs.GetInt("FullscreenEnabled", Screen.fullScreen ? 1 : 0) == 1;
    ApplyFullscreenState(savedFullscreen);

    if (fullscreenToggle != null)
    {
        fullscreenToggle.SetIsOnWithoutNotify(savedFullscreen);
    }
}

public void SetFullscreen(bool isFullscreen)
{
    ApplyFullscreenState(isFullscreen);
    PlayerPrefs.SetInt("FullscreenEnabled", isFullscreen ? 1 : 0);
    PlayerPrefs.Save();
}

private void ApplyFullscreenState(bool isFullscreen)
{
    FullScreenMode mode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

    if (isFullscreen)
    {
        Resolution res = Screen.currentResolution;
        Screen.SetResolution(res.width, res.height, mode);
    }
    else
    {
        Screen.fullScreenMode = mode;
        Screen.fullScreen = false;
    }
}

    public void OnContinueClicked()
    {
        bool hasSave = HasSaveFile();

        if (!hasSave)
        {
            if (noSaveMessageObject != null)
                noSaveMessageObject.SetActive(true);
            return;
        }

        GameSessionConfig.Instance.isContinueGame = true;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnOptionsClicked()
    {
        if (noSaveMessageObject != null) noSaveMessageObject.SetActive(false);
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
        if (controlPanel != null) controlPanel.SetActive(false);

        RefreshAllLocalizedTexts();
    }

    public void OnControlsClicked()
    {
        if (noSaveMessageObject != null) noSaveMessageObject.SetActive(false);
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (controlPanel != null) controlPanel.SetActive(true);

        RefreshAllLocalizedTexts();
    }

    public void OnBackFromControlsClicked()
    {
        OnOptionsClicked();
    }

    public void OnBackToMainClicked()
    {
        ShowMainPanel();
        RefreshAllLocalizedTexts();
    }

    public void OnExitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ShowMainPanel()
    {
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (controlPanel != null) controlPanel.SetActive(false);
        if (noSaveMessageObject != null) noSaveMessageObject.SetActive(false);
    }

    public void SelectEasy()
    {
        currentDifficultyIndex = 0;
        GameSessionConfig.Instance.SetDifficulty(GameDifficulty.Easy);
        GameSessionConfig.Instance.SetStartingRooms(easyRooms);
        ApplyDifficultyVisuals();
    }

    public void SelectNormal()
    {
        currentDifficultyIndex = 1;
        GameSessionConfig.Instance.SetDifficulty(GameDifficulty.Normal);
        GameSessionConfig.Instance.SetStartingRooms(normalRooms);
        ApplyDifficultyVisuals();
    }

    public void SelectHard()
    {
        currentDifficultyIndex = 2;
        GameSessionConfig.Instance.SetDifficulty(GameDifficulty.Hard);
        GameSessionConfig.Instance.SetStartingRooms(hardRooms);
        ApplyDifficultyVisuals();
    }

    private void ApplyDifficultyVisuals()
    {
        SetButtonTint(easyButton, currentDifficultyIndex == 0 ? easyColor : unselectedColor);
        SetButtonTint(mediumButton, currentDifficultyIndex == 1 ? mediumColor : unselectedColor);
        SetButtonTint(hardButton, currentDifficultyIndex == 2 ? hardColor : unselectedColor);

        UpdateRoomsLabel();
    }

    private void SetButtonTint(Button btn, Color color)
    {
        if (btn == null) return;

        Image img = btn.GetComponent<Image>();
        if (img != null)
            img.color = color;

        ColorBlock cb = btn.colors;
        cb.normalColor = color;
        cb.highlightedColor = color * 1.08f;
        cb.selectedColor = color;
        btn.colors = cb;
    }

    public void ConfirmStartGame()
    {
        GameSessionConfig.Instance.isContinueGame = false;
        SceneManager.LoadScene(gameplaySceneName);
    }

    private void UpdateRoomsLabel()
    {
        if (selectedRoomsLabel == null || GameSessionConfig.Instance == null)
            return;

        int rooms = GameSessionConfig.Instance.startingRoomsCount;
        bool isEn = GameSessionConfig.Instance.currentLanguage == GameLanguage.English;
        selectedRoomsLabel.text = isEn ? $"Starting rooms: {rooms}" : $"Liczba pokoi na start: {rooms}";
    }

    private void SetupLanguageUI()
    {
        if (languageDropdown != null)
        {
            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(new List<string> { "Polski", "English" });
            languageDropdown.value = (int)GameSessionConfig.Instance.currentLanguage;
            languageDropdown.RefreshShownValue();
        }
    }

    public void OnLanguageDropdownChanged(int index)
    {
        GameSessionConfig.Instance.SetLanguageByIndex(index);
        UpdateRoomsLabel();
        RefreshAllLocalizedTexts();
    }

    public void RefreshAllLocalizedTexts()
    {
        LocalizedText[] allTexts = FindObjectsByType<LocalizedText>(FindObjectsSortMode.None);
        foreach (LocalizedText lt in allTexts)
        {
            if (lt != null)
                lt.RefreshText();
        }
    }

    private bool HasSaveFile()
    {
        return PlayerPrefs.GetInt("HasSaveData", 0) == 1;
    }
}