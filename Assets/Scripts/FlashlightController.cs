using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    public Light flashlightSpotlight;
    public bool isTurnedOn = true;

    private HotbarController hotbar;
    private bool isHeldByPlayer;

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
            if (flashlightSpotlight != null)
                flashlightSpotlight.enabled = false;
        }
        else
        {
            DisableCollisionsInHand();
            PickupItem pickup = GetComponent<PickupItem>();
            if (pickup != null)
                pickup.enabled = false;

            if (flashlightSpotlight != null)
                flashlightSpotlight.enabled = isTurnedOn;
        }
    }

    void Start()
    {
        OnEnable();
    }

    void Update()
    {
        if (!isHeldByPlayer)
        {
            if (flashlightSpotlight != null && flashlightSpotlight.enabled)
                flashlightSpotlight.enabled = false;
            return;
        }

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            ToggleLight();
        }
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
        if (flashlightSpotlight != null)
        {
            flashlightSpotlight.enabled = isTurnedOn;
        }
    }
}