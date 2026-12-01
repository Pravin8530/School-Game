using UnityEngine;
public class PlayerInteract : MonoBehaviour
{
    public static PlayerInteract instance;

    [Header("Reycast Distance")]
    public float interactDistance = 4f;

    [Header("Pickable")]
    public IPickable targetPickable;  // item you,re currently looking at

    [Header("Interactable")]
    private IInteractables currentInteractable = null;
    private InventoryNew inventoryNew;
    public ElementCube heldElement;
    private Book heldBook;
    public float minHoldDistance = 1f;
    public float maxHoldDistance = 3f;

    [SerializeField] private LayerMask ignoreLayer;

    public void Awake()
    {
        inventoryNew = GetComponentInParent<InventoryNew>();
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }


    void Update()
    {
        DetectTargets();
        HandleInput();
    }


    public void DetectTargets()
    {
        targetPickable = null;
        currentInteractable = null;

        Ray ray = new Ray(transform.position, transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red);

        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance, ~ignoreLayer);

        System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));

        int highestPriority = -1;

        // foreach (RaycastHit hit in hits)
        // {

        //     DetectInteraction(hit, ref highestPriority);
        //     DetectPickable(hit);

        //     if (currentInteractable != null || targetPickable != null)
        //     {
        //         break;

        //     }

        //     if (!hit.collider.isTrigger)
        //     {
        //         break;
        //     }
        // }
        foreach (RaycastHit hit in hits)
        {
            DetectInteraction(hit, ref highestPriority);
            // if (hit.collider.GetComponent<Book>() == null)
            //     DetectPickable(hit);
            Book hitBook = hit.collider.GetComponentInParent<Book>();
            if (hitBook == null || !hitBook.IsOnShelf)
                DetectPickable(hit);

            if (currentInteractable != null || targetPickable != null) break;
            if (!hit.collider.isTrigger) break;
        }



        if (heldBook != null)
        {
            if (heldBook.isHolding)
            {
                // Vector3 target = ray.origin +
                //                 (ray.direction * heldBook.distanceFromCamera);

                // heldBook.MoveWithRay(target);
                float dist = Mathf.Clamp(heldBook.distanceFromCamera, minHoldDistance, Mathf.Min(maxHoldDistance, interactDistance));
                Vector3 target = ray.origin + (ray.direction * dist);
                heldBook.MoveWithRay(target);
            }
            else
            {
                heldBook = null;
            }
        }

    }

    public void DetectInteraction(RaycastHit hit, ref int highestPriority)
    {

        IInteractables interactable =
                hit.collider.GetComponent<IInteractables>();

        if (interactable != null && interactable.Priority >= highestPriority)
        {
            // if (interactable.Priority > highestPriority)
            // {
            highestPriority = interactable.Priority;
            currentInteractable = interactable;
            //}
        }

    }

    public void DetectPickable(RaycastHit hit)
    {
        IPickable pickable =
               hit.collider.GetComponentInParent<IPickable>();

        if (pickable != null)
        {
            targetPickable = pickable;
        }

    }



    public void HandleInput()
    {
        if (PlayerStateManager.Instance != null && PlayerStateManager.Instance.currentState != PlayerStateManager.PlayerState.HasImportantItem)
        {

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                inventoryNew.SelectSlot(0);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {

                inventoryNew.SelectSlot(1);
                return;
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                inventoryNew.SelectSlot(2);
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                inventoryNew.SelectSlot(3);
            }

            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                inventoryNew.SelectSlot(4);
            }

            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                inventoryNew.SelectSlot(5);
            }
        }


        // if (Input.GetKeyDown(KeyCode.Q))
        // {
        //     inventoryNew.Drop();
        //     return;
        // }




        // if (!Input.GetKeyDown(KeyCode.E))
        //     return;

        // GameObject heldObject = inventoryNew.HeldObject;

        // if (heldObject != null)
        // {
        //     Book book = heldObject.GetComponent<Book>();

        //     if (book != null)
        //     {
        //         book.Interact(inventoryNew);
        //         return;
        //     }
        // }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (heldBook != null && heldBook.isHolding)
            {
                heldBook.Interact(inventoryNew);
                heldBook = null;
                return;
            }
            inventoryNew.Drop();
            return;
        }

        if (!Input.GetKeyDown(KeyCode.E))
            return;
        GameObject heldObj = inventoryNew != null ? inventoryNew.HeldObject : null;
        if (heldObj != null)
        {
            Book heldInvBook = heldObj.GetComponent<Book>();
            if (heldInvBook != null && heldInvBook.bookShelf != null &&
                heldInvBook.bookShelf.IsNearShelf(heldObj.transform.position))
            {
                heldInvBook.PlaceOnShelf(inventoryNew);
                return;
            }
        }
        // ADD THIS: while holding a book, E only talks to the book
        if (heldBook != null && heldBook.isHolding)
        {
            TryInteract();
            return;
        }
        // Normal world pickup
        if (TryPickup())
            return;

        TryInteract();

    }


    bool TryPickup()
    {
        if (targetPickable == null || inventoryNew == null)
            return false;
        targetPickable.Interact(inventoryNew.hand);
        return true;
    }



    private void TryInteract()
    {
        if (heldBook != null && heldBook.isHolding)
        {
            if (heldBook.bookShelf != null && heldBook.bookShelf.IsNearShelf(heldBook.transform.position))
            {
                heldBook.Interact(inventoryNew);
                if (!heldBook.isHolding)
                    heldBook = null;
            }
            return;
        }

        if (currentInteractable == null)
            return;

        if (currentInteractable is Book book)
            heldBook = book;

        currentInteractable.Interact(inventoryNew);
    }

}
