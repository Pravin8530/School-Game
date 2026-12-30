using UnityEngine;
using State = PlayerStateManager.PlayerState;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class MountedPortrait : MonoBehaviour, IInteractables
{
    public int Priority => 1;
    public static MountedPortrait Active { get; private set; }
    public Camera view;
    public Transform portrait;
    [Min(.4f)] public float distance = .78f;
    public float sensitivity = 3f;

    Vector3 home;
    Quaternion rotation;
    State previous;
    GameObject held;
    BoxCollider frame;

    public void Interact(InventoryNew inventory)
    {
        var player = PlayerStateManager.Instance;
        if (Active || !player || !view || !portrait) return;
        previous = player.currentState;
        if (previous != State.Normal && previous != State.Crouching && previous != State.HoldingItem) return;

        home = transform.position;
        rotation = transform.rotation;
        frame = GetComponent<BoxCollider>();
        frame.enabled = false;
        held = inventory ? inventory.HeldObject : null;
        if (held && held.activeSelf) held.SetActive(false);
        else held = null;
        Active = this;
        player.SetState(State.Inspecting);

        // The imported picture lies in local XZ. Choose the face carrying the print.
        var eye = view.transform;
        float side = Mathf.Sign(Vector3.Dot(portrait.GetComponent<Renderer>().bounds.center -
            transform.TransformPoint(frame.center), transform.up));
        transform.rotation = Quaternion.LookRotation(eye.up, -side * eye.forward);
        Center();
    }

    void Center()
    {
        var eye = view.transform;
        transform.position = eye.position + eye.forward * distance - transform.TransformVector(frame.center);
    }

    void LateUpdate()
    {
        if (Active != this) return;
        if (!view) { Close(); return; }
        transform.Rotate(view.transform.up, -Input.GetAxis("Mouse X") * sensitivity, Space.World);
        transform.Rotate(view.transform.right, Input.GetAxis("Mouse Y") * sensitivity, Space.World);
        Center();
    }

    public void Close()
    {
        if (Active != this) return;
        Active = null;
        transform.SetPositionAndRotation(home, rotation);
        frame.enabled = true;
        if (held) held.SetActive(true);
        if (PlayerStateManager.Instance && PlayerStateManager.Instance.currentState == State.Inspecting)
            PlayerStateManager.Instance.SetState(previous);
    }

    void OnDisable() => Close();
}
