using UnityEngine;
using UnityEngine.InputSystem;

public class DroppedItemPickup : MonoBehaviour
{
    [Header("Dane przedmiotu")]
    public ItemData itemData;
    public int keyId = -1; // >= 0 gdy to karta dostępu, -1 gdy zwykły przedmiot (np. latarka)

    [Header("Podnoszenie i rączka")]
    public float pickupRange = 4.0f;
    public GameObject handPromptUI;
    public string preferredHandName = "PickupHandIcon";
    public string preferredHandTag = "pickup_hand";

    [Header("Animacja w świecie")]
    public bool enableSpinAndFloat = true;
    public float rotationSpeed = 60f;
    public float floatAmplitude = 0.06f;
    public float floatFrequency = 2.2f;

    [Header("Domyślna transformacja po podniesieniu")]
    public Vector3 defaultLocalPosition = Vector3.zero;
    public Vector3 defaultLocalEuler = Vector3.zero;
    public Vector3 defaultLocalScale = Vector3.one;
    private Vector3 initialWorldOrPrefabScale = Vector3.one;

    private static GameObject sharedHandUI;

    private Camera playerCamera;
    private HotbarController hotbar;
    private Vector3 spawnBasePos;
    private float floatSeed;
    private bool showingHand;
    private bool isCollected;

    void OnEnable()
    {
        isCollected = false;
        spawnBasePos = transform.position;
        floatSeed = Random.Range(0f, 100f);
        RefreshReferences();
        EnsureHandPromptConnected();
    }

    void OnDisable()
    {
        HideHand();
    }

    void OnDestroy()
    {
        HideHand();
    }

    public void InitializeDropped(ItemData data, int cardKeyId, Color? tintColor = null)
    {
        itemData = data;
        keyId = cardKeyId;
        spawnBasePos = transform.position;
        initialWorldOrPrefabScale = transform.localScale;
        isCollected = false;

        foreach (Collider col in GetComponentsInChildren<Collider>(true))
        {
            col.enabled = true;
            col.isTrigger = true;
        }

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>(true))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.detectCollisions = false;
        }

        if (tintColor.HasValue && keyId >= 0)
        {
            Color c = tintColor.Value;
            c.a = 1f;
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            {
                r.GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", c);
                mpb.SetColor("_Color", c);
                r.SetPropertyBlock(mpb);
            }
        }

        RefreshReferences();
        EnsureHandPromptConnected();
    }

    void Update()
    {
        if (isCollected)
            return;

        RefreshReferences();
        EnsureHandPromptConnected();

        if (enableSpinAndFloat)
        {
            float yOffset = Mathf.Sin((Time.time + floatSeed) * floatFrequency) * floatAmplitude;
            transform.position = new Vector3(spawnBasePos.x, spawnBasePos.y + yOffset, spawnBasePos.z);
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }

        bool canInteract = CanPickUpNow() && IsAimedAtObject();
        if (canInteract)
        {
            ShowHand();
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                CollectItem();
            }
        }
        else
        {
            HideHand();
        }
    }

    private void CollectItem()
    {
        if (hotbar == null)
            return;

        bool added = false;
        if (keyId >= 0)
        {
            added = hotbar.TryAddKeyCardToFreeSlot(keyId);
        }
        else if (itemData != null)
        {
            added = hotbar.addItem(itemData);
        }

        if (!added)
            return;

        isCollected = true;
        HideHand();

        transform.localPosition = defaultLocalPosition;
        transform.localRotation = Quaternion.Euler(defaultLocalEuler);
        transform.localScale = initialWorldOrPrefabScale;
        enabled = false;

        Destroy(gameObject);
    }

    private bool CanPickUpNow()
    {
        if (hotbar == null)
            return false;

        if (keyId >= 0)
        {
            if (hotbar.key_item == null)
                return false;
        }
        else if (itemData == null)
        {
            return false;
        }

        if (playerCamera != null)
        {
            return Vector3.Distance(playerCamera.transform.position, transform.position) <= pickupRange;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            return Vector3.Distance(player.transform.position, transform.position) <= pickupRange;
        }

        return false;
    }

    private bool IsAimedAtObject()
    {
        if (playerCamera == null)
            return false;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, pickupRange + 1.0f, ~0, QueryTriggerInteraction.Collide);

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTr = hits[i].transform;
            if (hitTr == transform || hitTr.IsChildOf(transform) || transform.IsChildOf(hitTr))
            {
                return true;
            }
        }

        Vector3 dirToItem = (transform.position - playerCamera.transform.position).normalized;
        return Vector3.Dot(playerCamera.transform.forward, dirToItem) >= 0.88f;
    }

    private void RefreshReferences()
    {
        if (playerCamera == null || !playerCamera.isActiveAndEnabled)
        {
            playerCamera = Camera.main;
        }

        if (hotbar == null)
        {
            GameObject invObj = GameObject.FindGameObjectWithTag("inventory");
            if (invObj != null)
                hotbar = invObj.GetComponent<HotbarController>();
            if (hotbar == null)
                hotbar = FindFirstObjectByType<HotbarController>();
        }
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
            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                if (t != null && t.gameObject.scene.IsValid() && t.name == preferredHandName)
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
                GameObject tagged = GameObject.FindGameObjectWithTag(preferredHandTag);
                if (tagged != null)
                {
                    handPromptUI = tagged;
                    sharedHandUI = handPromptUI;
                    return;
                }
            }
            catch (UnityException)
            {
            }
        }
    }

    private void ShowHand()
    {
        if (!showingHand)
        {
            showingHand = true;
            if (handPromptUI != null && !handPromptUI.activeSelf)
                handPromptUI.SetActive(true);
        }
    }

    private void HideHand()
    {
        if (showingHand)
        {
            showingHand = false;
            if (handPromptUI != null && handPromptUI.activeSelf)
                handPromptUI.SetActive(false);
        }
    }
}