
using System.Collections;
using StarterAssets;
using UnityEngine;
using DG.Tweening;

public class CardBoard : MonoBehaviour, IInteractables
{
    public int Priority => 1;

    
     [Header("Positions")]
    
     public Transform insidePosition;
     public Transform outsidePosition;
     public GameObject Player;

    [Header("Animation")]
    public float liftHeight = 0.5f;
    public float liftDuration = 0.35f;
    public float fallDuration = 0.3f;
    public float exitDuration = 0.35f;

    private FirstPersonController playerScript;
    private CharacterController controller;

    private bool playerInside;
    private bool transitioning;

    private float originalCameraMultiplier;

    private Vector3 originalPosition;

    private void Awake()
    {
        playerScript = Player.GetComponent<FirstPersonController>();
        controller = Player.GetComponent<CharacterController>();

        originalCameraMultiplier =
            playerScript.CrouchCameraHeightMultiplier;

        originalPosition = transform.position;
    }

    public void Interact(InventoryNew inventory)
    {
        if (transitioning) return;

        StartCoroutine(ToggleCardboard());
    }

    private IEnumerator ToggleCardboard()
    {
        transitioning = true;

        if (!playerInside)
        {
            yield return StartCoroutine(EnterBox());
        }
        else
        {
            yield return StartCoroutine(ExitBox());
        }

        transitioning = false;
    }

    private IEnumerator EnterBox()
    {
        yield return transform.DOMoveY(
            originalPosition.y + liftHeight,
            liftDuration
        ).SetEase(Ease.OutQuad).WaitForCompletion();

        playerScript.CrouchCameraHeightMultiplier = 0.8f;
        playerScript.SetForcedCrouch(true);

        yield return new WaitForEndOfFrame();

        MovePlayer(insidePosition);

        PlayerStateManager.Instance.SetState(
            PlayerStateManager.PlayerState.Hiding
        );

        playerInside = true;

        yield return transform.DOMoveY(
            originalPosition.y,
            fallDuration
        ).SetEase(Ease.OutBounce).WaitForCompletion();
    }

    private IEnumerator ExitBox()
    {
        yield return transform.DOMoveY(
            originalPosition.y + liftHeight,
            liftDuration
        ).SetEase(Ease.OutQuad).WaitForCompletion();

        playerScript.SetForcedCrouch(false);

        playerScript.CrouchCameraHeightMultiplier =
            originalCameraMultiplier;

        MovePlayer(outsidePosition);

        PlayerStateManager.Instance.SetState(
            PlayerStateManager.PlayerState.Normal
        );

        playerInside = false;

        yield return transform.DOMoveY(
            originalPosition.y,
            exitDuration
        ).SetEase(Ease.InQuad).WaitForCompletion();
    }

    private void MovePlayer(Transform target)
    {
        controller.enabled = false;

        Player.transform.SetPositionAndRotation(
            target.position,
            Quaternion.Euler(
                0f,
                target.eulerAngles.y,
                0f
            )
        );

        controller.enabled = true;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
