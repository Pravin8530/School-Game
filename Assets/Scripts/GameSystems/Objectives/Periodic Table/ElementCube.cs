using UnityEngine;

public class ElementCube : MonoBehaviour, IPickable
{
    public ElementType element;
    [SerializeField] Vector3 holdPosition;
    [SerializeField] Vector3 scale;
    [SerializeField] Vector3 rotation;
    public bool onBoard;

    public void Interact(Transform hand)
    {
        var player = PlayerInteract.instance;
        var camera = Camera.main;
        if (onBoard || !hand || !camera || !player || player.heldElement != null) return;

        var inventory = hand.GetComponentInParent<InventoryNew>();
        if (inventory) inventory.HideEveryObject();
        var body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        GetComponent<Collider>().enabled = false;
        transform.SetParent(camera.transform, false);
        transform.localPosition = holdPosition;
        transform.localScale = scale;
        transform.localRotation = Quaternion.Euler(rotation);
        player.heldElement = this;
        PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.HasImportantItem);
    }
}

public enum ElementType { H, He, Li, Be, B, C, N, O, Rn }
