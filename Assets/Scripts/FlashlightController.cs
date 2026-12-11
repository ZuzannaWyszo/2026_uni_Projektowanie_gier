using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    public Light flashlightSpotlight;
    public bool isTurnedOn = true;

    private HotbarController hotbar;
    private bool isHeldByPlayer;
    private bool isFlickering;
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
            StopFlickerIfRunning();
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
            StopFlickerIfRunning();
            if (flashlightSpotlight != null && flashlightSpotlight.enabled)
                flashlightSpotlight.enabled = false;
            return;
        }

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            ToggleLight();
        }

        if (flashlightSpotlight != null && !isFlickering)
        {
            flashlightSpotlight.enabled = isTurnedOn;
        }
    }

    public void TriggerSpawnFlicker(float duration = 1.2f, float flickerInterval = 0.08f)
    {
        RefreshHeldState();
        if (!isHeldByPlayer || flashlightSpotlight == null || !isTurnedOn)
            return;

        StopFlickerIfRunning();
        flickerRoutine = StartCoroutine(FlickerCoroutine(duration, flickerInterval));
    }

    private IEnumerator FlickerCoroutine(float duration, float flickerInterval)
    {
        isFlickering = true;
        float elapsed = 0f;
        bool state = false;

        while (elapsed < duration && isHeldByPlayer && isTurnedOn)
        {
            state = !state;
            if (flashlightSpotlight != null)
                flashlightSpotlight.enabled = state;

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }

        isFlickering = false;
        flickerRoutine = null;

        if (flashlightSpotlight != null)
            flashlightSpotlight.enabled = isHeldByPlayer && isTurnedOn;
    }

    private void StopFlickerIfRunning()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }
        isFlickering = false;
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
        if (flashlightSpotlight != null && !isFlickering)
        {
            flashlightSpotlight.enabled = isTurnedOn;
        }
    }
}