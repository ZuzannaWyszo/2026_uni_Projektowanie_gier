using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [TextArea]
    public string polishText;

    [TextArea]
    public string englishText;

    private TMP_Text textComponent;

    void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        RefreshText();
        if (GameSessionConfig.Instance != null)
            GameSessionConfig.Instance.OnLanguageChanged += RefreshText;
    }

    void OnDisable()
    {
        if (GameSessionConfig.Instance != null)
            GameSessionConfig.Instance.OnLanguageChanged -= RefreshText;
    }

    public void RefreshText()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();

        if (GameSessionConfig.Instance != null && GameSessionConfig.Instance.currentLanguage == GameLanguage.English)
            textComponent.text = englishText;
        else
            textComponent.text = polishText;
    }
}