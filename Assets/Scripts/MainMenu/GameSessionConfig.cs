using System;
using UnityEngine;

public enum GameLanguage
{
    Polish,
    English
}

public enum GameDifficulty
{
    Easy,
    Normal,
    Hard
}

public class GameSessionConfig : MonoBehaviour
{
    public static GameSessionConfig Instance { get; private set; }

    [Header("Liczba pokoi na start (liczba_pokoi)")]
    public int startingRoomsCount = 5;

    [Header("Tryb uruchomienia")]
    public bool isContinueGame = false;

    [Header("Język")]
    public GameLanguage currentLanguage = GameLanguage.Polish;

    [Header("Poziom trudności")]
    public GameDifficulty currentDifficulty = GameDifficulty.Normal;

    public event Action OnLanguageChanged;
    public event Action<GameDifficulty> OnDifficultyChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        currentLanguage = (GameLanguage)PlayerPrefs.GetInt("GameLanguage", (int)GameLanguage.Polish);
        startingRoomsCount = PlayerPrefs.GetInt("StartingRoomsCount", 5);
        currentDifficulty = (GameDifficulty)PlayerPrefs.GetInt("GameDifficulty", (int)GameDifficulty.Normal);
    }

    public void SetStartingRooms(int rooms)
    {
        startingRoomsCount = Mathf.Max(1, rooms);
        PlayerPrefs.SetInt("StartingRoomsCount", startingRoomsCount);
        PlayerPrefs.Save();
    }

    public void SetDifficulty(GameDifficulty difficulty)
    {
        currentDifficulty = difficulty;
        PlayerPrefs.SetInt("GameDifficulty", (int)currentDifficulty);
        PlayerPrefs.Save();
        OnDifficultyChanged?.Invoke(currentDifficulty);
    }

    public void SetLanguage(GameLanguage language)
    {
        if (currentLanguage == language)
            return;

        currentLanguage = language;
        PlayerPrefs.SetInt("GameLanguage", (int)currentLanguage);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    public void SetLanguageByIndex(int index)
    {
        if (index == 0)
            SetLanguage(GameLanguage.Polish);
        else
            SetLanguage(GameLanguage.English);
    }
}