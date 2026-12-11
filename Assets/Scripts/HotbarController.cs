using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HotbarController : MonoBehaviour
{
    public Image[] slotBackgrounds;
    public Image[] itemIcons;
    public TMP_Text[] slotNumberTexts;

    public ItemData[] items = new ItemData[5];

    public int key = -1;
    public ItemData key_item;
    public GameObject defaultKeyCardPrefab;
    public Vector3 keyCardLocalPosition = new Vector3(0.38f, -0.12f, 0.3f);
    public Vector3 keyCardLocalEuler = new Vector3(-10.12f, 90f, 0f);
    public Vector3 keyCardLocalScale = new Vector3(0.15f, 0.15f, 0.15f);

    public Transform dropOrigin;
    public float dropForwardOffset = 1.25f;
    public float dropDownOffset = -0.35f;
    public GameObject fallbackDropPrefab;

    public Transform itemHolder;
    public Vector3 defaultItemLocalPosition = Vector3.zero;
    public Vector3 defaultItemLocalEuler = Vector3.zero;
    public Vector3 defaultItemLocalScale = Vector3.one;

    public Color unselectedColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color selectedColor = new Color(1f, 1f, 1f, 1f);

    private int selectedSlot = 0;
    private GameObject currentHeldObject;
    private int[] slotKeyIds;

    // for saving
    public Dictionary<Vector3, GameObject> unsaved_picked_up_items = new Dictionary<Vector3, GameObject>();

    void Awake()
    {
        EnsureSlotKeyIds();
    }

    void Start()
    {
        EnsureSlotKeyIds();
        key = -1;
        UpdateUI();
        SelectSlot(selectedSlot);
    }

    public int GetHeldKeyId()
    {
        EnsureSlotKeyIds();

        if (items == null || selectedSlot < 0 || selectedSlot >= items.Length)
            return -1;

        if (items[selectedSlot] == null || items[selectedSlot] != key_item)
            return -1;

        return slotKeyIds[selectedSlot];
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll > 0f)
            {
                selectedSlot--;
                if (selectedSlot < 0) selectedSlot = slotBackgrounds.Length - 1;
                SelectSlot(selectedSlot);
            }
            else if (scroll < 0f)
            {
                selectedSlot++;
                if (selectedSlot >= slotBackgrounds.Length) selectedSlot = 0;
                SelectSlot(selectedSlot);
            }
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectSlot(0);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectSlot(1);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectSlot(2);
            if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectSlot(3);
            if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectSlot(4);

            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                DropSelectedSlot();
            }
        }
    }

    private void EnsureSlotKeyIds()
    {
        int len = items != null ? items.Length : 5;
        if (slotKeyIds == null || slotKeyIds.Length != len)
        {
            int[] next = new int[len];
            for (int i = 0; i < len; i++)
            {
                next[i] = (slotKeyIds != null && i < slotKeyIds.Length) ? slotKeyIds[i] : -1;
            }
            slotKeyIds = next;
        }
    }

    private GameObject ResolveKeyCardPrefab()
    {
        if (defaultKeyCardPrefab != null)
            return defaultKeyCardPrefab;

        return key_item != null ? key_item.prefab3D : null;
    }

    private void ApplyKeyNumberToObject(GameObject target, int cardKeyId, bool isKey)
    {
        if (target == null) return;

        bool showNumber = isKey && cardKeyId >= 0;
        string label = showNumber ? cardKeyId.ToString() : string.Empty;

        foreach (TMP_Text tmp in target.GetComponentsInChildren<TMP_Text>(true))
        {
            tmp.text = label;
            tmp.gameObject.SetActive(showNumber);
        }
    }

    public void SelectSlot(int index)
    {
        if (slotBackgrounds == null || slotBackgrounds.Length == 0) return;

        selectedSlot = Mathf.Clamp(index, 0, slotBackgrounds.Length - 1);

        for (int i = 0; i < slotBackgrounds.Length; i++)
        {
            if (slotBackgrounds[i] == null) continue;
            slotBackgrounds[i].color = (i == selectedSlot) ? selectedColor : unselectedColor;
        }

        UpdateHeldItem();
    }

    public void UpdateHeldItem()
    {
        EnsureSlotKeyIds();

        if (currentHeldObject != null)
        {
            Destroy(currentHeldObject);
            currentHeldObject = null;
        }

        if (itemHolder == null || selectedSlot < 0 || selectedSlot >= items.Length || items[selectedSlot] == null)
            return;

        ItemData activeItem = items[selectedSlot];
        bool isKey = (activeItem == key_item);
        int activeKeyId = isKey ? slotKeyIds[selectedSlot] : -1;

        GameObject prefabToSpawn = isKey ? ResolveKeyCardPrefab() : activeItem.prefab3D;

        if (prefabToSpawn != null)
        {
            currentHeldObject = Instantiate(prefabToSpawn, itemHolder);

            if (isKey)
            {
                currentHeldObject.transform.localPosition = keyCardLocalPosition;
                currentHeldObject.transform.localRotation = Quaternion.Euler(keyCardLocalEuler);
                currentHeldObject.transform.localScale = keyCardLocalScale;
            }
            else
            {
                currentHeldObject.transform.localPosition = defaultItemLocalPosition;
                currentHeldObject.transform.localRotation = Quaternion.Euler(defaultItemLocalEuler);
                currentHeldObject.transform.localScale = defaultItemLocalScale;
            }

            ApplyKeyNumberToObject(currentHeldObject, activeKeyId, isKey);

            foreach (Collider col in currentHeldObject.GetComponentsInChildren<Collider>(true))
                col.enabled = false;
            foreach (Rigidbody rb in currentHeldObject.GetComponentsInChildren<Rigidbody>(true))
            {
                rb.isKinematic = true;
                rb.detectCollisions = false;
            }
        }
    }

    public void UpdateUI()
    {
        EnsureSlotKeyIds();
        if (itemIcons == null) return;

        for (int i = 0; i < itemIcons.Length; i++)
        {
            Image icon = itemIcons[i];
            if (icon == null) continue;

            TMP_Text numText = (slotNumberTexts != null && i < slotNumberTexts.Length) ? slotNumberTexts[i] : null;

            bool hasItem = i < items.Length && items[i] != null && items[i].itemIcon != null;
            if (hasItem)
            {
                icon.sprite = items[i].itemIcon;
                icon.preserveAspect = true;
                icon.color = Color.white;
                icon.enabled = true;

                int slotKey = slotKeyIds[i];
                bool isKeySlot = (items[i] == key_item && slotKey >= 0);

                if (numText != null)
                {
                    numText.text = isKeySlot ? slotKey.ToString() : string.Empty;
                    numText.gameObject.SetActive(isKeySlot);
                }
            }
            else
            {
                icon.sprite = null;
                icon.color = Color.white;
                icon.enabled = false;

                if (numText != null)
                {
                    numText.text = string.Empty;
                    numText.gameObject.SetActive(false);
                }
            }
        }
    }

    public bool HasItem(ItemData item)
    {
        if (item == null) return false;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == item) return true;
        }
        return false;
    }

    public bool HasKey(int requiredKey)
    {
        EnsureSlotKeyIds();
        if (requiredKey < 0) return false;
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == key_item && slotKeyIds[i] == requiredKey)
                return true;
        }
        return false;
    }

    private int FindFirstFreeSlot()
    {
        int maxSlots = slotBackgrounds != null && slotBackgrounds.Length > 0 ? slotBackgrounds.Length : items.Length;
        for (int i = 0; i < items.Length && i < maxSlots; i++)
        {
            bool hasIconSprite = itemIcons != null && i < itemIcons.Length && itemIcons[i] != null && itemIcons[i].sprite != null && itemIcons[i].enabled;
            if (items[i] == null && !hasIconSprite)
            {
                return i;
            }
        }
        return -1;
    }

    public bool TryAddKeyCardToFreeSlot(int cardKeyId)
    {
        EnsureSlotKeyIds();
        if (key_item == null || cardKeyId < 0)
            return false;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == key_item && slotKeyIds[i] == cardKeyId)
            {
                UpdateUI();
                if (i == selectedSlot)
                    UpdateHeldItem();
                return true;
            }
        }

        int freeSlot = FindFirstFreeSlot();
        if (freeSlot != -1)
        {
            items[freeSlot] = key_item;
            slotKeyIds[freeSlot] = cardKeyId;
            key = cardKeyId;
            UpdateUI();
            if (freeSlot == selectedSlot)
                UpdateHeldItem();
            return true;
        }

        return false;
    }

    public void set_key(int newKey)
    {
        EnsureSlotKeyIds();
        this.key = newKey;

        if (key_item == null || newKey < 0)
        {
            UpdateHeldItem();
            return;
        }

        if (TryAddKeyCardToFreeSlot(newKey))
            return;

        SpawnDroppedWorldObject(key_item, newKey);
    }

    public bool addItem(ItemData item)
    {
        EnsureSlotKeyIds();
        if (item == null) return false;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == item)
            {
                return false;
            }
        }

        int freeSlot = FindFirstFreeSlot();
        if (freeSlot != -1)
        {
            items[freeSlot] = item;
            slotKeyIds[freeSlot] = -1;
            UpdateUI();
            if (freeSlot == selectedSlot)
                UpdateHeldItem();
            return true;
        }

        return false;
    }

    public void DropSelectedSlot()
    {
        EnsureSlotKeyIds();
        if (items == null || selectedSlot < 0 || selectedSlot >= items.Length)
            return;

        ItemData itemToDrop = items[selectedSlot];
        int keyToDrop = (itemToDrop == key_item) ? slotKeyIds[selectedSlot] : -1;

        if (itemToDrop == null && keyToDrop < 0)
            return;

        SpawnDroppedWorldObject(itemToDrop, keyToDrop);

        items[selectedSlot] = null;
        slotKeyIds[selectedSlot] = -1;

        UpdateUI();
        UpdateHeldItem();
    }

    private void SpawnDroppedWorldObject(ItemData item, int cardKeyId)
    {
        GameObject prefabToSpawn = null;
        if (cardKeyId >= 0)
        {
            prefabToSpawn = ResolveKeyCardPrefab();
        }
        else if (item != null && item.prefab3D != null)
        {
            prefabToSpawn = item.prefab3D;
        }
        else
        {
            prefabToSpawn = fallbackDropPrefab;
        }

        if (prefabToSpawn == null)
        {
            Debug.LogWarning("Brak prefabu do wyrzucenia przedmiotu.");
            return;
        }

        Transform origin = dropOrigin != null ? dropOrigin : (Camera.main != null ? Camera.main.transform : transform);
        Vector3 flatForward = origin.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.001f)
            flatForward = transform.forward;
        flatForward.Normalize();

        Vector3 spawnPos = origin.position + flatForward * dropForwardOffset + Vector3.up * dropDownOffset;
        GameObject dropped = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        bool isKey = cardKeyId >= 0;
        dropped.transform.localScale = isKey ? Vector3.one * 0.15f : defaultItemLocalScale;
        ApplyKeyNumberToObject(dropped, cardKeyId, isKey);

        PickupItem oldPickup = dropped.GetComponentInChildren<PickupItem>(true);
        if (oldPickup != null)
            oldPickup.enabled = false;

        DroppedItemPickup pickup = dropped.GetComponent<DroppedItemPickup>();
        if (pickup == null)
            pickup = dropped.AddComponent<DroppedItemPickup>();

        pickup.InitializeDropped(item, cardKeyId, null);
    }
}