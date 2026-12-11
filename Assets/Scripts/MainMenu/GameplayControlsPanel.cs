using UnityEngine;
using UnityEngine.InputSystem;

public class HoldKeyControlsOverlay : MonoBehaviour
{
    public GameObject sideControlsPrefab;
    public Transform uiParent;
    public Key holdKey = Key.L;

    private GameObject panelInstance;

    void Start()
    {
        if (uiParent == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null) uiParent = canvas.transform;
        }

        if (sideControlsPrefab != null && uiParent != null)
        {
            panelInstance = Instantiate(sideControlsPrefab, uiParent, false);
            panelInstance.SetActive(false);
        }
    }

    void Update()
    {
        if (panelInstance == null || Keyboard.current == null) return;

        bool isHeld = Keyboard.current[holdKey].isPressed;
        if (panelInstance.activeSelf != isHeld)
        {
            panelInstance.SetActive(isHeld);
            if (isHeld)
            {
                foreach (LocalizedText lt in panelInstance.GetComponentsInChildren<LocalizedText>(true))
                {
                    if (lt != null) lt.RefreshText();
                }
            }
        }
    }
}