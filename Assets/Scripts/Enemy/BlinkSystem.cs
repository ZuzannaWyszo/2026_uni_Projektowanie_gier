using UnityEngine;
using UnityEngine.UI;

public class BlinkSystem : MonoBehaviour
{
    [Header("Blink Meter (100 -> 0)")]
    public Image blinkBarFill;
    public Slider blinkSlider;
    public float maxBlinkValue = 100f;
    public float drainPerSecond = 12f;

    [Header("Closed Eyes Duration")]
    public float minClosedEyeDuration = 0.25f;
    public float blinkFadeDuration = 0.06f;

    [Header("Holding Space")]
    public bool drainFasterWhileHoldingSpace = true;
    public float holdDrainMultiplier = 2.5f;
    public bool resetCounterWhenSpaceTriggered = true;

    [Header("Blink Eyelid Overlay")]
    public CanvasGroup eyelidOverlay;

    public bool IsBlinking { get; private set; }

    private float currentBlinkValue;
    private float closedTimer = 0f;
    private float currentAlpha = 0f;
    private bool isForcedClosed = false;

    void Start()
    {
        currentBlinkValue = maxBlinkValue;

        if (blinkSlider != null)
        {
            blinkSlider.minValue = 0f;
            blinkSlider.maxValue = maxBlinkValue;
            blinkSlider.value = currentBlinkValue;
        }

        if (eyelidOverlay != null)
        {
            eyelidOverlay.alpha = 0f;
            eyelidOverlay.blocksRaycasts = false;
            eyelidOverlay.interactable = false;
        }

        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartMinClosedWindow();
            if (resetCounterWhenSpaceTriggered)
                currentBlinkValue = maxBlinkValue;
        }

        bool spaceHeld = Input.GetKey(KeyCode.Space);

        if (spaceHeld)
        {
            float rate = drainPerSecond * (drainFasterWhileHoldingSpace ? holdDrainMultiplier : 1f);
            currentBlinkValue -= rate * Time.deltaTime;
            if (currentBlinkValue <= 0f)
                currentBlinkValue = maxBlinkValue;
        }
        else if (!isForcedClosed)
        {
            currentBlinkValue -= drainPerSecond * Time.deltaTime;
            if (currentBlinkValue <= 0f)
            {
                currentBlinkValue = maxBlinkValue;
                StartMinClosedWindow();
            }
        }

        if (isForcedClosed)
        {
            closedTimer -= Time.deltaTime;
            if (closedTimer <= 0f)
            {
                closedTimer = 0f;
                isForcedClosed = false;
            }
        }

        bool eyesShouldBeClosed = spaceHeld || isForcedClosed;
        IsBlinking = eyesShouldBeClosed;

        UpdateOverlay(eyesShouldBeClosed);
        UpdateUI();
    }

    void StartMinClosedWindow()
    {
        isForcedClosed = true;
        closedTimer = minClosedEyeDuration;
        IsBlinking = true;
    }

    void UpdateOverlay(bool closed)
    {
        float targetAlpha = closed ? 1f : 0f;

        if (blinkFadeDuration <= 0f)
            currentAlpha = targetAlpha;
        else
            currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, Time.deltaTime / blinkFadeDuration);

        if (eyelidOverlay != null)
            eyelidOverlay.alpha = currentAlpha;
    }

    void UpdateUI()
    {
        float normalized = maxBlinkValue > 0f ? Mathf.Clamp01(currentBlinkValue / maxBlinkValue) : 0f;

        if (blinkBarFill != null)
            blinkBarFill.fillAmount = normalized;

        if (blinkSlider != null)
            blinkSlider.value = currentBlinkValue;
    }
}