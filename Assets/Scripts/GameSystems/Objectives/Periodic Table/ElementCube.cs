using UnityEngine;

public class ElementCube : Pickable
{
    public ElementType element;
    public bool onBoard;
    [SerializeField] Vector3 holdPosition;
    [SerializeField] Vector3 rotation;

    private ItemData data;
    private Sprite icon;

    public override void Interact(Transform hand)
    {
        if (onBoard || isPickedup || !hand) return;
        var inventory = hand.GetComponentInParent<InventoryNew>();
        if (!inventory || System.Array.IndexOf(inventory.slots, null) < 0) return;

        if (!data) CreateItem();
        // Convert the original camera pose to a normal hand grip.
        Camera view = inventory.cam ? inventory.cam : Camera.main;
        if (view && holdPosition != Vector3.zero)
        {
            holdPositionOffset = hand.InverseTransformPoint(view.transform.TransformPoint(holdPosition));
            Quaternion facing = view.transform.rotation * Quaternion.Euler(rotation);
            holdRotationOffset = (Quaternion.Inverse(hand.rotation) * facing).eulerAngles;
        }
        base.Interact(hand);
    }

    private void CreateItem()
    {
        data = ScriptableObject.CreateInstance<ItemData>();
        data.itemName = element.ToString();
        data.throwSpeed = 4f;
        var image = Resources.Load<Texture2D>("ElementIcons/" + element);
        if (image)
        {
            icon = Sprite.Create(image, new Rect(0, 0, image.width, image.height), Vector2.one * 0.5f);
            data.icon = icon;
        }
        if (!TryGetComponent(out WorldItem item)) item = gameObject.AddComponent<WorldItem>();
        item.itemData = data;
    }

    void OnDestroy()
    {
        if (icon) Destroy(icon);
        if (data) Destroy(data);
    }
}

public enum ElementType { H, He, Li, Be, B, C, N, O, Rn }
