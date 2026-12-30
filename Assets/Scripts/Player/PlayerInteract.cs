using UnityEngine;
public class PlayerInteract : MonoBehaviour
{
    public static PlayerInteract instance;

    [Header("Raycast Distance")]
    public float interactDistance = 4f;

    [Header("Pickable")]
    public IPickable targetPickable;  // item you're currently looking at

    [Header("Interactable")]
    private IInteractables currentInteractable = null;
    private InventoryNew inventoryNew;
    public ElementCube heldElement;
    private BookShelf aimedShelf;
    private Vector3 shelfPoint;
    private Book aimedBook;
    private BookShelf slidingShelf;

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
        // Inside the box, E exits even when looking through the slit.
        if (CardBoard.Active)
        {
            if (Input.GetKeyDown(KeyCode.E)) CardBoard.Active.Interact(inventoryNew);
            return;
        }

        if (MountedPortrait.Active)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
                MountedPortrait.Active.Close();
            return;
        }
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


        aimedBook = null;
        aimedShelf = null;
        foreach (RaycastHit hit in hits)
        {
            Book book = hit.collider.GetComponentInParent<Book>();
            if (book && book.IsOnShelf)
            {
                aimedShelf = book.bookShelf;
                aimedBook = book;
                shelfPoint = hit.point;
                break;
            }
            else if (hit.collider.isTrigger && hit.collider.TryGetComponent<BookShelf>(out var shelf))
            {
                if (slidingShelf != shelf && (!inventoryNew || !inventoryNew.HeldObject ||
                    !inventoryNew.HeldObject.TryGetComponent<Book>(out var held) || held.bookShelf != shelf))
                    continue;

                aimedShelf = shelf;
                shelfPoint = hit.point;
                break;
            }

            DetectInteraction(hit, ref highestPriority);
            DetectPickable(hit);
            if (currentInteractable != null || targetPickable != null || !hit.collider.isTrigger) break;
        }

        if (!slidingShelf) return;
        if (aimedShelf == slidingShelf) slidingShelf.Preview(shelfPoint);
        else CancelSlide();
    }

    private void CancelSlide()
    {
        if (slidingShelf) slidingShelf.FinishSlide(true);
        slidingShelf = null;
    }

    private void OnDisable() => CancelSlide();

    public void DetectInteraction(RaycastHit hit, ref int highestPriority)
    {

        IInteractables interactable =
                hit.collider.GetComponent<IInteractables>();

        if (interactable != null && interactable.Priority >= highestPriority)
        {
           
            highestPriority = interactable.Priority;
            currentInteractable = interactable;
           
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
        if (!inventoryNew) return;
        if (slidingShelf)
        {
            if (Input.GetKeyDown(KeyCode.Q)) CancelSlide();
            else if (Input.GetKeyDown(KeyCode.E)) UseTarget();
            return;
        }
        var player = PlayerStateManager.Instance;
        if (player && player.currentState != PlayerStateManager.PlayerState.HasImportantItem)
        {
            for (int i = 0; i < 6; i++)
            {
                if (!Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) continue;
                inventoryNew.SelectSlot(i);
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            inventoryNew.Drop();
            return;
        }
        if (Input.GetKeyDown(KeyCode.E)) UseTarget();
    }

    public void UseTarget()
    {
        if (slidingShelf)
        {
            slidingShelf.FinishSlide(false);
            slidingShelf = null;
            return;
        }

        var held = inventoryNew.HeldObject;
        if (aimedShelf && held && held.TryGetComponent<Book>(out var book))
        {
            aimedShelf.ReturnBook(book, inventoryNew, shelfPoint);
            return;
        }

        if (aimedBook && aimedShelf.BeginSlide(aimedBook))
        {
            slidingShelf = aimedShelf;
            return;
        }

        if (targetPickable != null) targetPickable.Interact(inventoryNew.hand);
        else currentInteractable?.Interact(inventoryNew);
    }
}

