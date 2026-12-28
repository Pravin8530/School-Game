using UnityEngine;

public class ElementSlot : MonoBehaviour, IInteractables
{
    public ElementType requiredElement;
    public bool isFilled;
    public Transform GhostelementPosition;
    public float zOffset = -3f;
    public int Priority => 1;

    public void PlaceElementIntoDedicatedPosition(ElementCube cube)
    {
        if (isFilled || !cube || cube.onBoard || cube.element != requiredElement) return;
        cube.onBoard = true;
        cube.transform.SetParent(GhostelementPosition, false);
        cube.transform.localPosition = Vector3.right * zOffset;
        cube.transform.localRotation = Quaternion.identity;
        cube.transform.localScale = Vector3.one;
        cube.GetComponent<Rigidbody>().isKinematic = true;
        cube.GetComponent<Collider>().enabled = true;
        isFilled = true;
        GetComponent<Collider>().enabled = false;
        if (PeriodicTableCollapse.instance)
        {
            PeriodicTableCollapse.instance.RetireSpare(requiredElement);
            PeriodicTableCollapse.instance.CheckCompletion();
        }
    }

    public void Interact(InventoryNew inventory)
    {
        var player = PlayerInteract.instance;
        if (!player || !player.heldElement || isFilled) return;
        PlaceElementIntoDedicatedPosition(player.heldElement);
        if (!isFilled) return;
        player.heldElement = null;
        PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);
    }
}

