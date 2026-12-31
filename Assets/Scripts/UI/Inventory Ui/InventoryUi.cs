using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public InventoryNew inventory;
    public Image[] slotIcons;
    public Image[] frames = new Image[0];
    public UnityEngine.UI.Button[] buttons = new UnityEngine.UI.Button[0];
    public Text heldLabel;
    public Sprite emptyFrame, filledFrame, heldFrame, fallbackIcon;

    private ItemData[] shownItems;
    private GameObject[] shownObjects;
    private int lastSelection = -2;

    void Awake()
    {
        // The scene also contains an inactive player template.
        if (!inventory || !inventory.gameObject.activeInHierarchy)
            inventory = FindFirstObjectByType<InventoryNew>();

        GetComponent<Canvas>().pixelPerfect = true;
        if (heldLabel) heldLabel.fontSize = 18;

        foreach (var frame in frames)
        {
            var number = frame.GetComponentInChildren<Text>();
            if (!number) continue;
            number.fontSize = 14;
            number.rectTransform.sizeDelta = new Vector2(18, 20);
        }

        shownItems = new ItemData[slotIcons.Length];
        shownObjects = new GameObject[slotIcons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].onClick.AddListener(() => Select(index));
        }
    }

    void Select(int index)
    {
        if (inventory && Time.timeScale > 0) inventory.SelectSlot(index);
    }

    void LateUpdate()
    {
        if (!inventory) return;
        int selected = inventory.selectedSlot;
        bool changed = selected != lastSelection;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            var item = inventory.slots[i];
            var obj = inventory.heldObjects[i];
            if (!changed && shownItems[i] == item && shownObjects[i] == obj) continue;

            shownItems[i] = item;
            shownObjects[i] = obj;
            var pickup = obj ? obj.GetComponent<WorldItem>() : null;
            bool held = item && i == selected;
            var image = slotIcons[i];
            image.enabled = item != null;
            image.sprite = item ? item.icon : null;
            if (item && pickup && pickup.inventoryIcon) image.sprite = pickup.inventoryIcon;
            if (item && !image.sprite) image.sprite = fallbackIcon;

            if (i < frames.Length)
            {
                frames[i].sprite = held ? heldFrame : item ? filledFrame : emptyFrame;
                frames[i].rectTransform.localScale = Vector3.one * (held ? 1.08f : 1f);
            }

            if (held && heldLabel)
                heldLabel.text = pickup && !string.IsNullOrWhiteSpace(pickup.inventoryLabel)
                    ? pickup.inventoryLabel : item.itemName;
        }

        if (heldLabel)
            heldLabel.enabled = selected >= 0 && selected < inventory.slots.Length && inventory.slots[selected];
        lastSelection = selected;
    }
}

