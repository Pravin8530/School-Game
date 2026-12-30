using System.Collections;
using DG.Tweening;
using StarterAssets;
using UnityEngine;
using Unity.Cinemachine;

public class CardBoard : MonoBehaviour, IInteractables
{
    public int Priority => 1;
    public static CardBoard Active { get; private set; }

    [Header("Positions")]
    public Transform insidePosition;
    public Transform outsidePosition;
    public GameObject Player;
    public bool exitWhereYouEntered = true;

    [Header("Animation")]
    public float liftHeight = .5f;
    public float liftDuration = .35f;
    public float fallDuration = .3f;
    public float exitDuration = .35f;

    [Header("View through the slit")]
    [Tooltip("Box-local position just behind the centre of the cutout.")]
    public Vector3 peekPosition = new Vector3(-.028f, .15f, .22f);
    public float lookSpeed = 2f;

    private CharacterController controller;
    private Transform eyes;
    private Rigidbody boxBody;
    private GameObject heldItem;
    private PlayerStateManager.PlayerState oldState;

    private Vector3 boxPosition;
    private Vector3 entryPosition;
    private Quaternion entryRotation;
    private Vector3 eyePosition;
    private Quaternion eyeRotation;

    private bool wasKinematic;
    private bool busy;
    private float yaw;
    private float pitch;

    private Vector3 ViewPoint()
    {
        // The textured carton has a floor pivot. The prototypes use a centre pivot.
        Transform marker = transform.Find("PeekCamera");
        if (!marker) return peekPosition;

        // Keep the lens far enough behind the cutout to see the cardboard edges.
        return marker.localPosition - Vector3.forward * .37f;
    }

    private void Awake()
    {
        controller = Player.GetComponent<CharacterController>();
        eyes = Player.GetComponent<FirstPersonController>().CinemachineCameraTarget.transform;
        boxBody = GetComponent<Rigidbody>();
    }

    public void Interact(InventoryNew inventory)
    {
        if (busy) return;
        if (Active == this)
        {
            StartCoroutine(ExitBox());
            return;
        }

        if (Active || !insidePosition) return;
        oldState = PlayerStateManager.Instance.currentState;
        if (oldState != PlayerStateManager.PlayerState.Normal &&
            oldState != PlayerStateManager.PlayerState.Crouching &&
            oldState != PlayerStateManager.PlayerState.HoldingItem) return;

        heldItem = inventory ? inventory.HeldObject : null;
        if (heldItem && !heldItem.activeSelf) heldItem = null;
        StartCoroutine(EnterBox());
    }

    private IEnumerator EnterBox()
    {
        Active = this;
        busy = true;
        boxPosition = transform.position;
        entryPosition = Player.transform.position;
        entryRotation = Player.transform.rotation;
        eyePosition = eyes.localPosition;
        eyeRotation = eyes.localRotation;
        yaw = pitch = 0;

        if (boxBody)
        {
            wasKinematic = boxBody.isKinematic;
            boxBody.isKinematic = true;
        }
        if (heldItem) heldItem.SetActive(false);
        controller.enabled = false;
        PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Hiding);

        yield return LiftBox();
        // Place the camera just behind the opening, facing out.
        Vector3 view = boxPosition + transform.TransformVector(ViewPoint());
        Quaternion turn = transform.rotation;
        Vector3 localView = Quaternion.Inverse(turn) * (view - insidePosition.position);
        yield return MovePlayer(insidePosition.position, turn, localView, Quaternion.identity);
        yield return LowerBox();
        busy = false;
        CinemachineCore.CameraUpdatedEvent.AddListener(AlignView);
    }

    // Keep the final camera centred, even when the follow rig adjusts for collisions.
    private void AlignView(CinemachineBrain brain)
    {
        if (brain.OutputCamera != Camera.main) return;
        Vector3 position = transform.TransformPoint(ViewPoint());
        Quaternion rotation = transform.rotation * Quaternion.Euler(pitch, yaw, 0);
        brain.OutputCamera.transform.SetPositionAndRotation(position, rotation);
    }

    private void Update()
    {
        if (Active != this || busy) return;
        yaw += Input.GetAxis("Mouse X") * lookSpeed;
        pitch -= Input.GetAxis("Mouse Y") * lookSpeed;
        yaw = Mathf.Clamp(yaw, -22f, 22f);
        pitch = Mathf.Clamp(pitch, -9f, 9f);
        eyes.localRotation = Quaternion.Euler(pitch, yaw, 0);
    }

    private IEnumerator ExitBox()
    {
        busy = true;
        CinemachineCore.CameraUpdatedEvent.RemoveListener(AlignView);
        yield return LiftBox();
        Vector3 exit = entryPosition;
        if (!exitWhereYouEntered && outsidePosition) exit = outsidePosition.position;
        yield return MovePlayer(exit, entryRotation, eyePosition, eyeRotation);
        yield return LowerBox();
        RestorePlayer();
    }

    private IEnumerator LiftBox()
    {
        yield return transform.DOMoveY(boxPosition.y + liftHeight, liftDuration)
            .SetEase(Ease.InOutSine).WaitForCompletion();
    }

    private IEnumerator LowerBox()
    {
        yield return transform.DOMoveY(boxPosition.y, fallDuration)
            .SetEase(Ease.OutQuad).WaitForCompletion();
    }

    private IEnumerator MovePlayer(Vector3 position, Quaternion rotation, Vector3 cameraPosition, Quaternion cameraRotation)
    {
        Player.transform.DORotateQuaternion(rotation, exitDuration).SetEase(Ease.InOutSine);
        eyes.DOLocalMove(cameraPosition, exitDuration).SetEase(Ease.InOutSine);
        eyes.DOLocalRotateQuaternion(cameraRotation, exitDuration).SetEase(Ease.InOutSine);
        yield return Player.transform.DOMove(position, exitDuration).SetEase(Ease.InOutSine).WaitForCompletion();
    }

    private void RestorePlayer()
    {
        if (controller) controller.enabled = true;
        if (heldItem) heldItem.SetActive(true);
        if (boxBody) boxBody.isKinematic = wasKinematic;
        if (PlayerStateManager.Instance) PlayerStateManager.Instance.SetState(oldState);
        Active = null;
        busy = false;
    }

    private void OnDisable()
    {
        if (Active != this) return;
        CinemachineCore.CameraUpdatedEvent.RemoveListener(AlignView);
        StopAllCoroutines();
        transform.DOKill();
        transform.position = boxPosition;
        if (Player && eyes)
        {
            Player.transform.DOKill();
            eyes.DOKill();
            Player.transform.SetPositionAndRotation(entryPosition, entryRotation);
            eyes.SetLocalPositionAndRotation(eyePosition, eyeRotation);
        }
        RestorePlayer();
    }
}



