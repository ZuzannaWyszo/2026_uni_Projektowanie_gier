using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    public Light flashlightSpotlight;
    public bool isTurnedOn = true;

    [Header("Proximity Flicker")]
    public float baseFlickerInterval = 0.14f;
    public float minFlickerInterval = 0.045f;
    public bool accelerateNearEnemy = true;

    private HotbarController hotbar;
    private bool isHeldByPlayer;
    private bool isFlickering;
    private float proximityCloseness;
    private Coroutine flickerRoutine;

    void Awake()
    {
        if (flashlightSpotlight == null)
            flashlightSpotlight = GetComponentInChildren<Light>(true);
    }

    void OnEnable()
    {
        RefreshHeldState();

        if (!isHeldByPlayer)
        {
            isTurnedOn = false;
            StopFlicker();
            if (flashlightSpotlight != null)
                flashlightSpotlight.enabled = false;
        }
        else
        {
            DisableCollisionsInHand();
            PickupItem pickup = GetComponent<PickupItem>();
            if (pickup != null)
                pickup.enabled = false;

            if (flashlightSpotlight != null && !isFlickering)
                flashlightSpotlight.enabled = isTurnedOn;
        }
    }

    void Start()
    {
        OnEnable();
    }

    void Update()
    {
        RefreshHeldState();

        if (!isHeldByPlayer)
        {
            StopFlicker();
            if (flashlightSpotlight != null && flashlightSpotlight.enabled)
                flashlightSpotlight.enabled = false;
            return;
        }

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            ToggleLight();
        }

        if (!isTurnedOn || !isFlickering)
        {
            if (flashlightSpotlight != null)
                flashlightSpotlight.enabled = isHeldByPlayer && isTurnedOn;
        }
    }

    public void SetProximityFlicker(bool shouldFlicker, float closeness = 0f)
    {
        proximityCloseness = Mathf.Clamp01(closeness);
        RefreshHeldState();

        if (!shouldFlicker || !isHeldByPlayer || !isTurnedOn || flashlightSpotlight == null)
        {
            StopFlicker();
            return;
        }

        if (!isFlickering)
        {
            flickerRoutine = StartCoroutine(ProximityFlickerLoop());
        }
    }

    private IEnumerator ProximityFlickerLoop()
    {
        isFlickering = true;
        bool lightState = false;

        while (isHeldByPlayer && isTurnedOn && flashlightSpotlight != null)
        {
            lightState = !lightState;
            flashlightSpotlight.enabled = lightState;

            float interval = baseFlickerInterval;
            if (accelerateNearEnemy)
            {
                interval = Mathf.Lerp(baseFlickerInterval, minFlickerInterval, proximityCloseness);
            }

            yield return new WaitForSeconds(Mathf.Max(0.02f, interval));
        }

        isFlickering = false;
        flickerRoutine = null;

        if (flashlightSpotlight != null)
            flashlightSpotlight.enabled = isHeldByPlayer && isTurnedOn;
    }

    private void StopFlicker()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }

        isFlickering = false;

        if (flashlightSpotlight != null)
            flashlightSpotlight.enabled = isHeldByPlayer && isTurnedOn;
    }

    private void RefreshHeldState()
    {
        if (hotbar == null)
            hotbar = FindFirstObjectByType<HotbarController>();

        if (hotbar != null && hotbar.itemHolder != null)
        {
            isHeldByPlayer = transform.IsChildOf(hotbar.itemHolder);
        }
        else
        {
            isHeldByPlayer = GetComponent<PickupItem>() == null && transform.root.CompareTag("Player");
        }
    }

    private void DisableCollisionsInHand()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>(true))
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
    }

    private void ToggleLight()
    {
        isTurnedOn = !isTurnedOn;
        if (!isTurnedOn)
        {
            StopFlicker();
        }
        else if (flashlightSpotlight != null && !isFlickering)
        {
            flashlightSpotlight.enabled = true;
        }
    }
}