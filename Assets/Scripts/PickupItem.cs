using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour
{
    public ItemData itemData;
    public float pickupRange = 4.5f;
    public bool selectSlotOnPickup = true;
    public bool setCollidersToTrigger = true;
    public bool disableLightsOnGround = true;

    public GameObject handPromptUI;
    public string preferredHandName = "PickupHandIcon";
    public string preferredHandTag = "pickup_hand";

    private static GameObject sharedHandUI;

    private Transform playerTransform;
    private Camera playerCamera;
    private HotbarController hotbar;
    private Light[] childLights;
    private bool wasShowingHandForThisItem;

    public bool enableIdleAnimation = true;
    public float floatAmplitude = 0.08f;
    public float floatFrequency = 2.0f;
    public float rotationSpeed = 45f;

    private Vector3 basePosition;
    private Quaternion initialLocalRotation;
    private float animSeed;
    private bool isPickedUp;

    void Awake()
    {
        basePosition = transform.position;
        initialLocalRotation = transform.localRotation;
        animSeed = Random.Range(0f, 100f);

        childLights = GetComponentsInChildren<Light>(true);
        if (disableLightsOnGround)
        {
            SetLightsEnabled(false);
        }
    }

    void Start()
    {
        // Na wypadek gdyby spawner ustawił pozycję po Awake
        basePosition = transform.position;
        initialLocalRotation = transform.localRotation;

        if (setCollidersToTrigger)
        {
            foreach (Collider col in GetComponentsInChildren<Collider>(true))
            {
                col.isTrigger = true;
            }
        }

        RefreshReferences();
        EnsureHandPromptConnected();

        if (handPromptUI != null && !wasShowingHandForThisItem)
        {
            handPromptUI.SetActive(false);
        }
    }

    void OnDisable()
    {
        ReleaseHandIfOwned();
    }

    void OnDestroy()
    {
        ReleaseHandIfOwned();
    }

    void Update()
    {
        if (isPickedUp)
            return;

        if (enableIdleAnimation)
        {
            AnimateFloatingItem();
        }

        RefreshReferences();
        EnsureHandPromptConnected();

        bool shouldShowHand = CanBePickedUpNow() && IsAimedAtThisObject();

        if (shouldShowHand)
        {
            wasShowingHandForThisItem = true;
            SetHandVisible(true);
        }
        else if (wasShowingHandForThisItem)
        {
            wasShowingHandForThisItem = false;
            SetHandVisible(false);
        }

        if (!shouldShowHand)
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryPickup();
        }
    }

    private void StopAndResetIdleAnimation()
    {
        enableIdleAnimation = false;
        isPickedUp = true;
        transform.position = basePosition;
        transform.localRotation = initialLocalRotation;
    }

    private void EnsureHandPromptConnected()
    {
        if (handPromptUI != null)
        {
            sharedHandUI = handPromptUI;
            return;
        }

        if (sharedHandUI != null)
        {
            handPromptUI = sharedHandUI;
            return;
        }

        if (!string.IsNullOrEmpty(preferredHandName))
        {
            Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < allTransforms.Length; i++)
            {
                Transform t = allTransforms[i];
                if (t == null || !t.gameObject.scene.IsValid())
                    continue;

                if (t.name == preferredHandName)
                {
                    handPromptUI = t.gameObject;
                    sharedHandUI = handPromptUI;
                    return;
                }
            }
        }

        if (!string.IsNullOrEmpty(preferredHandTag))
        {
            try
            {
                GameObject taggedObj = GameObject.FindGameObjectWithTag(preferredHandTag);
                if (taggedObj != null)
                {
                    handPromptUI = taggedObj;
                    sharedHandUI = handPromptUI;
                    return;
                }
            }
            catch (UnityException)
            {
            }
        }

        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for (int c = 0; c < canvases.Length; c++)
        {
            Transform[] children = canvases[c].GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                string lower = children[i].name.ToLowerInvariant();
                if (lower.Contains("hand") || lower.Contains("raczk"))
                {
                    handPromptUI = children[i].gameObject;
                    sharedHandUI = handPromptUI;
                    return;
                }
            }
        }
    }

    private void AnimateFloatingItem()
    {
        float offsetY = Mathf.Sin((Time.time + animSeed) * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(basePosition.x, basePosition.y + offsetY, basePosition.z);
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void RefreshReferences()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (playerCamera == null || !playerCamera.isActiveAndEnabled)
        {
            playerCamera = Camera.main;
        }

        if (hotbar == null)
        {
            GameObject invObj = GameObject.FindGameObjectWithTag("inventory");
            if (invObj != null) hotbar = invObj.GetComponent<HotbarController>();
            if (hotbar == null) hotbar = FindFirstObjectByType<HotbarController>();
        }
    }

    private bool CanBePickedUpNow()
    {
        if (itemData == null || hotbar == null)
            return false;

        if (hotbar.HasItem(itemData) && itemData != hotbar.key_item)
            return false;

        if (playerTransform != null)
        {
            Vector3 a = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
            Vector3 b = new Vector3(transform.position.x, 0f, transform.position.z);
            if (Vector3.Distance(a, b) <= pickupRange)
                return true;
        }

        if (playerCamera != null)
        {
            if (Vector3.Distance(playerCamera.transform.position, transform.position) <= pickupRange + 1.0f)
                return true;
        }

        return false;
    }

    private bool IsAimedAtThisObject()
    {
        if (playerCamera == null)
            return false;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, pickupRange + 1.5f, ~0, QueryTriggerInteraction.Collide);

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTransform = hits[i].transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform) || transform.IsChildOf(hitTransform))
            {
                return true;
            }
        }

        Vector3 toItem = (transform.position - playerCamera.transform.position).normalized;
        float dot = Vector3.Dot(playerCamera.transform.forward, toItem);
        return dot >= 0.85f;
    }

    private void TryPickup()
    {
        StopAndResetIdleAnimation();
        SetLightsEnabled(true);

        if (hotbar.addItem(itemData))
        {

            if (selectSlotOnPickup)
            {
                hotbar.unsaved_picked_up_items[gameObject.transform.localPosition] = itemData.prefab3D;

                for (int i = 0; i < hotbar.items.Length; i++)
                {
                    if (hotbar.items[i] == itemData)
                    {
                        hotbar.SelectSlot(i);
                        break;
                    }
                }
            }

            wasShowingHandForThisItem = false;
            SetHandVisible(false);

            //for resetting the item if player dies and the item is not saved
           


            Destroy(gameObject);
        }
        else
        {
            isPickedUp = false;
            if (disableLightsOnGround)
                SetLightsEnabled(false);
        }
    }

    private void ReleaseHandIfOwned()
    {
        if (wasShowingHandForThisItem)
        {
            wasShowingHandForThisItem = false;
            SetHandVisible(false);
        }
    }

    private void SetLightsEnabled(bool state)
    {
        if (childLights == null) return;
        foreach (Light l in childLights)
        {
            if (l != null) l.enabled = state;
        }
    }

    private void SetHandVisible(bool visible)
    {
        if (handPromptUI != null && handPromptUI.activeSelf != visible)
        {
            handPromptUI.SetActive(visible);
        }
    }
}