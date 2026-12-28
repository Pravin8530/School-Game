using System.Collections;
using UnityEngine;

public class DoubleDoor : MonoBehaviour, IInteractables
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    private int priority = 1;
    public int Priority => priority;

    [Header("Door Settings")]
    public RotationAxis rotationAxis = RotationAxis.Y;
    [Range(-180f, 180f)]
    public float openAngle = 90f;
    public float openSpeed = 5f;

    [Header("Rotating Doors")]
    public GameObject leftDoor;
    public GameObject rightDoor;

    private Quaternion closeLeftDoorRot;
    private Quaternion closeRightDoorRot;

    private Coroutine currentRoutine;
    private bool isOpen;
    private bool isRotating;

    void Start()
    {
        closeLeftDoorRot = leftDoor.transform.localRotation;
        closeRightDoorRot = rightDoor.transform.localRotation;
    }

    public void Interact(InventoryNew inventory)
    {
        if (isRotating) return;

        isOpen = !isOpen;

        Vector3 axis = GetAxisVector();
        Quaternion openLeftDoorRot = closeLeftDoorRot * Quaternion.Euler(axis * openAngle);
        Quaternion openRightDoorRot = closeRightDoorRot * Quaternion.Euler(axis * -openAngle);

        Quaternion leftTargetRot = isOpen ? openLeftDoorRot : closeLeftDoorRot;
        Quaternion rightTargetRot = isOpen ? openRightDoorRot : closeRightDoorRot;

        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine = StartCoroutine(DoorRoutine(leftTargetRot, rightTargetRot));
    }

    private Vector3 GetAxisVector()
    {
        return rotationAxis switch
        {
            RotationAxis.X => Vector3.right,
            RotationAxis.Y => Vector3.up,
            RotationAxis.Z => Vector3.forward,
            _ => Vector3.up
        };
    }

    public IEnumerator DoorRoutine(Quaternion leftRot, Quaternion rightRot)
    {
        isRotating = true;

        while (Quaternion.Angle(leftDoor.transform.localRotation, leftRot) > 0.1f)
        {
            leftDoor.transform.localRotation = Quaternion.Slerp(leftDoor.transform.localRotation, leftRot, Time.deltaTime * openSpeed);
            rightDoor.transform.localRotation = Quaternion.Slerp(rightDoor.transform.localRotation, rightRot, Time.deltaTime * openSpeed);
            yield return null;
        }

        leftDoor.transform.localRotation = leftRot;
        rightDoor.transform.localRotation = rightRot;

        isRotating = false;
        currentRoutine = null;
    }
}
