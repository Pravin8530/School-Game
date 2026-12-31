using UnityEngine;

public class WorldItem : MonoBehaviour
{
    public ItemData itemData;

    [Tooltip("Optional. Use this when two different objects share puzzle data.")]
    public Sprite inventoryIcon;
    public string inventoryLabel;
}
