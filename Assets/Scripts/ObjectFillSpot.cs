using UnityEngine;
using System.Collections;
public class ObjectFillSpot : MonoBehaviour, IInteractables
{
     private int priority =1;
     public int Priority => priority;
     public Transform handlePoint;
     private bool handleInstalled;
     public string requiredItemName = "Fuse"; // The name of the item required to fill this spot
      
    public void Interact(InventoryNew inventory)
    {
          if (inventory == null)
            return;


        if (!handleInstalled)
        {
            ItemData itemData = inventory.HeldItem;

            if (itemData == null || itemData.itemName != requiredItemName) return;
            if (handlePoint == null) return;

            GameObject Fuse = inventory.HeldObject;
            if (Fuse == null) return;

            inventory.RemoveHeldItem(Fuse);

            Rigidbody rb = Fuse.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);

            Collider collider = Fuse.GetComponent<Collider>();
            if (collider != null) collider.enabled = false;

            Fuse.transform.SetParent(handlePoint);
            Fuse.transform.localPosition = Vector3.zero;
            Fuse.transform.localRotation = Quaternion.identity;

             handleInstalled = true;

             GameEventBus.Publish(gameEventType.FuseInstalled, "Fuse filled in the printer!");
            
        }


    }
}
