using System.Collections;
using UnityEngine;

public class Pickable : MonoBehaviour, IPickable
{
    [Header("Hand pose")]
    [Tooltip("Point on the item that rests at the hand. Use Edit Hand Pivot in Scene view.")]
    [SerializeField] internal Vector3 handPivot;
    [SerializeField] internal Vector3 holdPositionOffset;
    [SerializeField] internal Vector3 holdRotationOffset;

    [Header("Pickup motion")]
    [SerializeField, Min(.05f)] internal float pickupDuration = .46f;
    [SerializeField, Min(0)] internal float arcHeight = .105f;
    [Tooltip("Distance towards the camera before easing forward into place, in metres.")]
    [SerializeField, Range(0, .5f)] internal float pullback = .055f;

    [Tooltip("Subtle speed lines during the approach. Set to zero to disable.")]
    [SerializeField, Range(0, 2)] internal float motionStrength = 1f;

    [Header("Runtime")]
    public Rigidbody rb;
    public Collider col;
    public bool isPickedup;

    public Vector3 HoldPositionOffset => holdPositionOffset;
    public Vector3 HoldRotationOffset => holdRotationOffset;
    private Coroutine pickupRoutine;
    private InventoryNew pendingInventory;

    protected void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    public virtual void Interact(Transform hand)
    {
        if (isPickedup || !hand) return;

        var player = PlayerStateManager.Instance;
        if (player && player.currentState == PlayerStateManager.PlayerState.HasImportantItem) return;

        if (TryGetComponent<Book>(out var book) && !book.Take(hand)) return;

        var inventory = hand.GetComponentInParent<InventoryNew>();
        if (inventory && TryGetComponent<WorldItem>(out var item))
        {
            if (!item.itemData || !inventory.BeginPickup(this)) return;
            pendingInventory = inventory;
        }

        isPickedup = true;
        if (player) player.SetState(PlayerStateManager.PlayerState.HoldingItem);
        if (AddressablesAudioManager.Instance) AddressablesAudioManager.Instance.PlaySfx("PickUp");
        if (!book && !(this is ElementCube) && TryGetComponent<Renderer>(out var visual)) visual.enabled = true;
        if (col) col.enabled = false;
        if (rb)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        pickupRoutine = StartCoroutine(PickupRoutine(hand));
    }

    public void ApplyHandPose()
    {
        SetGrip(holdPositionOffset, Quaternion.Euler(holdRotationOffset));
    }

    internal void SetGrip(Vector3 grip, Quaternion rotation)
    {
        Vector3 pivot = Vector3.Scale(handPivot, transform.localScale);
        transform.SetLocalPositionAndRotation(grip - rotation * pivot, rotation);
    }

    private IEnumerator PickupRoutine(Transform hand)
    {
        var inventory = hand.GetComponentInParent<InventoryNew>();
        Camera view = inventory && inventory.cam ? inventory.cam : Camera.main;
        yield return PickupFlight.Fly(this, hand, view);
        pickupRoutine = null;

        // Only register the key after the inventory accepts it.
        if (pendingInventory)
        {
            if (!TryGetComponent<WorldItem>(out var item) || !item.itemData ||
                !inventory.AddItem(item.itemData, gameObject))
            {
                transform.SetParent(null, true);
                ResetPickup();
                yield break;
            }
        }

        pendingInventory = null;
        if (TryGetComponent<KeyItem>(out var key))
            KeyItem.RegisterKey(key.keyID);
    }

    private void OnDisable()
    {
        if (pendingInventory) ResetPickup();
    }

    public void ResetPickup()
    {
        if (pendingInventory) pendingInventory.CancelPickup(this);
        pendingInventory = null;
        if (pickupRoutine != null) StopCoroutine(pickupRoutine);
        pickupRoutine = null;
        isPickedup = false;
        if (col) col.enabled = true;
        if (!rb) return;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}






