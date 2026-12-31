using UnityEngine;
public class TankLadder : MonoBehaviour, IInteractables
{
    public SchoolTank tank;
    public Vector3 bottom, top;
    public bool requiresEmpty, exit;
    public int Priority => 1;
    public void Interact(InventoryNew inventory) => tank.Climb(inventory,this);
}
