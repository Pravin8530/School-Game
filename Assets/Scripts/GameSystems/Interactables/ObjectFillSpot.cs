using System.Collections;
using UnityEngine;

public class ObjectFillSpot : MonoBehaviour, IInteractables
{
    public int Priority => 1;
    public Transform handlePoint;
    public string requiredItemName = "Fuse";
    [Min(0.1f)] public float insertionSeconds = 1.15f;
    private bool occupied;
    private FuseFeedback feedback;

    void Start()
    {
        if (handlePoint && handlePoint.name == "FuseSocket")
            feedback = gameObject.AddComponent<FuseFeedback>();
    }

    public void Interact(InventoryNew inventory)
    {
        if (occupied || !handlePoint || inventory == null) return;
        if (inventory.HeldItem == null || inventory.HeldItem.itemName != requiredItemName) return;

        GameObject fuse = inventory.HeldObject;
        if (!fuse) return;

        occupied = true;
        inventory.RemoveHeldItem(fuse);
        StartCoroutine(Install(fuse));
    }

    private IEnumerator Install(GameObject fuse)
    {
        yield return SocketMotion.Insert(fuse, handlePoint, insertionSeconds);
        if (feedback) feedback.PowerOn(handlePoint);
        GameEventBus.Publish(gameEventType.FuseInstalled, "Fuse installed!");
    }
}
