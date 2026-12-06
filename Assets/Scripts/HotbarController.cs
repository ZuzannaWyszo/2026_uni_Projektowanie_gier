using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    public Image[] slotBackgrounds;
    public Image[] itemIcons;

    public ItemData[] items = new ItemData[5];

    public int key = -1;
    public ItemData key_item;
    public GameObject[] keyCardPrefabs;
    public Color[] keyCardColors;
    public Vector3 keyCardLocalPosition = new Vector3(0.38f, -0.12f, 0.3f);
    public Vector3 keyCardLocalEuler = new Vector3(-10.12f, 90f, 0f);
    public Vector3 keyCardLocalScale = new Vector3(0.15f, 0.15f, 0.15f);

    public Transform itemHolder;
    public Vector3 defaultItemLocalPosition = Vector3.zero;
    public Vector3 defaultItemLocalEuler = Vector3.zero;
    public Vector3 defaultItemLocalScale = Vector3.one;

    public Color unselectedColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color selectedColor = new Color(1f, 1f, 1f, 1f);

    private int selectedSlot = 0;
    private GameObject currentHeldObject;
    private int[] slotKeyIds;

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

        GameObject prefabToSpawn = activeItem.prefab3D;
        if (isKey && activeKeyId >= 0 && keyCardPrefabs != null && activeKeyId < keyCardPrefabs.Length && keyCardPrefabs[activeKeyId] != null)
        {
            prefabToSpawn = keyCardPrefabs[activeKeyId];
        }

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

            bool hasItem = i < items.Length && items[i] != null && items[i].itemIcon != null;
            if (hasItem)
            {
                icon.sprite = items[i].itemIcon;
                icon.preserveAspect = true;
                icon.enabled = true;

                int slotKey = slotKeyIds[i];
                if (items[i] == key_item && slotKey >= 0 && keyCardColors != null && slotKey < keyCardColors.Length)
                {
                    Color c = keyCardColors[slotKey];
                    c.a = 1f;
                    icon.color = c;
                }
                else
                {
                    Color c = icon.color;
                    c.r = 1f;
                    c.g = 1f;
                    c.b = 1f;
                    c.a = 1f;
                    icon.color = c;
                }
            }
            else
            {
                icon.sprite = null;
                icon.color = Color.white;
                icon.enabled = false;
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

    public void set_key(int newKey)
    {
        EnsureSlotKeyIds();
        this.key = newKey;

        if (key_item == null || newKey < 0)
        {
            UpdateHeldItem();
            return;
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == key_item && slotKeyIds[i] == newKey)
            {
                UpdateUI();
                if (i == selectedSlot)
                    UpdateHeldItem();
                return;
            }
        }

        int freeSlot = FindFirstFreeSlot();
        if (freeSlot != -1)
        {
            items[freeSlot] = key_item;
            slotKeyIds[freeSlot] = newKey;
            UpdateUI();
            if (freeSlot == selectedSlot)
                UpdateHeldItem();
            return;
        }

        Debug.Log("Inventory is full");
    }

    public bool addItem(ItemData item)
    {
        EnsureSlotKeyIds();
        if (item == null) return false;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == item)
            {
                Debug.Log("You have " + item.itemName + " in your inventory already");
                return false;
            }
        }

        int freeSlot = FindFirstFreeSlot();
        if (freeSlot != -1)
        {
            items[freeSlot] = item;
            slotKeyIds[freeSlot] = -1;
            Debug.Log(item.itemName + " added");
            UpdateUI();
            if (freeSlot == selectedSlot)
                UpdateHeldItem();
            return true;
        }

        Debug.Log("Inventory is full");
        return false;
    }
}