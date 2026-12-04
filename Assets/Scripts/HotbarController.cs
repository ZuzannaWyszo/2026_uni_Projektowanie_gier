using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    [Header("UI Elements")]
    public Image[] slotBackgrounds;
    public Image[] itemIcons;

    [Header("Equipment")]
    public ItemData[] items = new ItemData[5];

    [Header("Equipment")]
    public int key;
    public ItemData key_item;

    [Header("Place of holding item")]
    public Transform itemHolder;

    [Header("Colors")]
    public Color unselectedColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color selectedColor = new Color(1f, 1f, 1f, 1f);

    private int selectedSlot = 0;
    private GameObject currentHeldObject;

    void Start()
    {
        UpdateUI();
        SelectSlot(selectedSlot);
        key = -1;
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
        if (currentHeldObject != null)
        {
            Destroy(currentHeldObject);
            currentHeldObject = null;
        }

        if (itemHolder != null && selectedSlot < items.Length && items[selectedSlot] != null && items[selectedSlot].prefab3D != null)
        {
            currentHeldObject = Instantiate(items[selectedSlot].prefab3D, itemHolder);
            currentHeldObject.transform.localPosition = Vector3.zero;
            currentHeldObject.transform.localRotation = Quaternion.identity;
        }
    }

    public void UpdateUI()
    {
        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (itemIcons[i] == null) continue;

            if (i < items.Length && items[i] != null && items[i].itemIcon != null)
            {
                itemIcons[i].sprite = items[i].itemIcon;
                itemIcons[i].enabled = true;
            }
            else
            {
                itemIcons[i].sprite = null;
                itemIcons[i].enabled = false;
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

    public void set_key(int key)
    {
        this.key = key;
        addItem(key_item);
    }

    public bool addItem(ItemData item)
    {
        if (item == null) return false;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == item && item == key_item)
                return false;

            if (items[i] == item)
            {
                Debug.Log("You have " + item.itemName + " in your inventory already");
                return false;
            }
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                items[i] = item;
                Debug.Log(item.itemName + " added");
                UpdateUI();
                if (i == selectedSlot)
                    UpdateHeldItem();
                return true;
            }
        }

        Debug.Log("Inventory is full");
        return false;
    }
}