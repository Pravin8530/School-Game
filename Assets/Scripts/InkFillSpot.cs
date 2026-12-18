using UnityEngine;
using System.Collections;
public class InkFillSpot : MonoBehaviour, IInteractables
{
     private int priority =1;
     public int Priority => priority;
     public Transform handlePoint;
     private bool handleInstalled;
    
   public void Interact(InventoryNew inventory)
    {
          if (inventory == null)
            return;


        if (!handleInstalled)
        {
            ItemData itemData = inventory.HeldItem;

            if (itemData == null || itemData.itemName != "Ink") return;
            if (handlePoint == null) return;

            GameObject handle = inventory.HeldObject;
            if (handle == null) return;

            inventory.RemoveHeldItem(handle);

            Rigidbody rb = handle.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);

            Collider collider = handle.GetComponent<Collider>();
            if (collider != null) collider.enabled = false;

            handle.transform.SetParent(handlePoint);
            handle.transform.localPosition = Vector3.zero;
            handle.transform.localRotation = Quaternion.identity;

             handleInstalled = true;

             GameEventBus.Publish(gameEventType.InkCollected, "Ink filled in the printer!");
            
        }


    }
}
