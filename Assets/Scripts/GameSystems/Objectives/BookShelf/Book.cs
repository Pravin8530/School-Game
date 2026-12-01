using UnityEngine;

public class Book : MonoBehaviour, IInteractables
{
    [SerializeField] public float distanceFromCamera = 1.2f;
    public bool IsHolding { get; private set; }
    public bool isHolding => IsHolding;
    public int Priority => 1;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float interactCooldown = 0.15f;

    [Header("References")]
    public BookShelf bookShelf;
    public string bookColor;

    public bool IsOnShelf => bookShelf != null && transform.IsChildOf(bookShelf.transform);

    private Transform targetSlot;
    private float lastInteractTime = -10f;

    public void Interact(InventoryNew inventory)
    {
        if (Time.time - lastInteractTime < interactCooldown)
            return;
         
         if (!IsHolding && !IsOnShelf)
            return;
         
        lastInteractTime = Time.time;

        if (!IsHolding)
        {
            IsHolding = true;
            targetSlot = null;

            SetPickableEnabled(false);
            SetPhysicsKinematic(true);

            inventory?.RemoveHeldItem(gameObject);
            transform.SetParent(null);

            bookShelf?.OnBookPickedUp(this);
            PlayerStateManager.Instance?.SetState(PlayerStateManager.PlayerState.BookInteract);
            return;
        }

        bool placedOnShelf = bookShelf != null && bookShelf.TryPlaceBook(this, transform.position);

        inventory?.RemoveHeldItem(gameObject);
        IsHolding = false;

        if (placedOnShelf)
        {
            SetPickableEnabled(false);
            SetPhysicsKinematic(true);
        }
        else
        {
            DropBook(inventory);
            return;
        }

        PlayerStateManager.Instance?.SetState(PlayerStateManager.PlayerState.Normal);
    }

    public void DropBook(InventoryNew inventory)
    {
        IsHolding = false;
        targetSlot = null;

        inventory?.RemoveHeldItem(gameObject);
        transform.SetParent(null);

        SetPhysicsKinematic(false);
        SetPickableEnabled(true);

        PlayerStateManager.Instance?.SetState(PlayerStateManager.PlayerState.Normal);
    }

    public void MoveWithRay(Vector3 targetPosition)
    {
        if (!IsHolding)
            return;

        targetPosition.y = transform.position.y;

        if (bookShelf != null)
            targetPosition = bookShelf.ClampPositionToShelf(targetPosition);

        transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        bookShelf?.OnBookHover(transform.position);
    }

   
    public void SetTargetSlot(Transform slot)
    {
        targetSlot = slot;
    }

    private void Update()
    {
        if (IsHolding || targetSlot == null)
            return;

        transform.position = Vector3.Lerp(transform.position, targetSlot.position, moveSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetSlot.rotation, moveSpeed * Time.deltaTime);

        // if (Vector3.Distance(transform.position, targetSlot.position) < 0.01f)
        // {
        //     transform.SetPositionAndRotation(targetSlot.position, targetSlot.rotation);
        //     targetSlot = null;
        // }
        if (Vector3.Distance(transform.position, targetSlot.position) < 0.01f &&
            Quaternion.Angle(transform.rotation, targetSlot.rotation) < 0.5f)
        {
            transform.SetPositionAndRotation(targetSlot.position, targetSlot.rotation);
            targetSlot = null;
        }
    }

    private void SetPickableEnabled(bool enabled)
    {
        Pickable pickable = GetComponent<Pickable>();
        if (pickable == null)
            return;

        if (!enabled)
            pickable.ResetPickup();

        pickable.enabled = enabled;

        if (enabled)
            pickable.ResetPickup();
    }

    private void SetPhysicsKinematic(bool kinematic)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = kinematic;
            rb.useGravity = !kinematic;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
            col.isTrigger = false;
        }
    }

    public void PlaceOnShelf(InventoryNew inventory)
    {
        if (bookShelf == null) return;

        bool placed = bookShelf.TryPlaceBook(this, transform.position);
        if (!placed) return;

        IsHolding = false;
       // targetSlot = null;

        inventory?.RemoveHeldItem(gameObject);
        transform.SetParent(bookShelf.transform, true);

        Pickable pickable = GetComponent<Pickable>();
        if (pickable != null)
        {
            pickable.ResetPickup();
            pickable.enabled = false;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        PlayerStateManager.Instance?.SetState(PlayerStateManager.PlayerState.Normal);
    }
}