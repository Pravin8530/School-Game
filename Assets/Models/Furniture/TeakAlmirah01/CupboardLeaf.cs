using UnityEngine;

public class CupboardLeaf : MonoBehaviour, IInteractables
{
    public DoubleDoor doors;
    public int Priority => doors.Priority;
    public void Interact(InventoryNew inventory) => doors.Interact(inventory);
}
