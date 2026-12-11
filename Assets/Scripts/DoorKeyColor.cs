using TMPro;
using UnityEngine;

public class DoorKeyColor : MonoBehaviour
{
    public int requiredKey = -1;
    public TMP_Text[] keyNumberTexts;
    public bool autoFindChildTexts = true;
    public bool hideNumberWhenNoKey = true;

    void Awake()
    {
        FindTextsIfNeeded();
        ApplyKeyNumber();
    }

    void OnValidate()
    {
        FindTextsIfNeeded();
        ApplyKeyNumber();
    }

    private void FindTextsIfNeeded()
    {
        if (autoFindChildTexts && (keyNumberTexts == null || keyNumberTexts.Length == 0))
            keyNumberTexts = GetComponentsInChildren<TMP_Text>(true);
    }

    public void SetRequiredKey(int newKey)
    {
        requiredKey = newKey;
        ApplyKeyNumber();
    }

    public void ApplyKeyNumber()
    {
        if (keyNumberTexts == null) return;

        bool showNumber = requiredKey > 0 || (!hideNumberWhenNoKey && requiredKey >= 0);
        string label = requiredKey.ToString();

        foreach (TMP_Text txt in keyNumberTexts)
        {
            if (txt == null) continue;
            txt.text = showNumber ? label : string.Empty;
            txt.gameObject.SetActive(showNumber);
        }
    }
}