using UnityEngine;
using System.Collections;

public class SpiningHandle2 : MonoBehaviour, IInteractables
{
    public int Priority => 1;

    [Header("References")]
    public Transform handlePoint;
    public Transform spinningPart;
    public Transform targetObject;
    [Header("Wheel (Self)")]
    public float spinDuration = 2f;
    public float rotationAmount = 360f;
    public Vector3 rotationAxis = Vector3.forward;

    [Header("Target Object Rotation")]
    public float targetObjectRotation = 90f;

    [Header("Handle insertion")]
    [Min(.1f)] public float insertDuration = 1.05f;
    [Min(0f)] public float lift = .075f;
    [Min(0f)] public float seatPause = .12f;
    private bool installing;
    private bool handleInstalled;
    private bool isSpinning;
    private bool mechanismCompleted;
    [SerializeField] private bool requireDoubleinteraction;

    public void Interact(InventoryNew inventory)
    {
        if (inventory == null || installing || !targetObject)
            return;


        if (!handleInstalled)
        {
            ItemData itemData = inventory.HeldItem;

            if (itemData == null || itemData.itemName != "Spining Handle") return;
            if (handlePoint == null) return;

            GameObject handle = inventory.HeldObject;
            if (handle == null) return;

            inventory.RemoveHeldItem(handle);

            Rigidbody rb = handle.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);

            Collider collider = handle.GetComponent<Collider>();
            if (collider != null) collider.enabled = false;

            installing = true;
            StartCoroutine(Insert(handle.transform));
            return;
        }


        if (isSpinning || mechanismCompleted)
            return;

        if (targetObject == null)
        {
            return;
        }

        if (requireDoubleinteraction == true)
        {
            StartCoroutine(SpinMechanism());
        }

    }

    private IEnumerator Insert(Transform handle)
    {
        handle.SetParent(null, true);
        Vector3 start = handle.position;
        Quaternion initial = handle.rotation;
        float height = Mathf.Min(lift, Vector3.Distance(start, handlePoint.position) * .15f);
        float duration = Mathf.Max(.1f, insertDuration);
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            if (!handle || !handlePoint)
            {
                installing = false;
                yield break;
            }
            float t = elapsed / duration;
            float travel = Mathf.SmoothStep(0f, 1f, t);
            float align = Mathf.SmoothStep(0f, 1f, t / .78f);
            Vector3 arc = Vector3.up * (height * 4f * travel * (1f - travel));
            handle.SetPositionAndRotation(Vector3.Lerp(start, handlePoint.position, travel) + arc,
                Quaternion.Slerp(initial, handlePoint.rotation, align));
            yield return null;
        }

        handle.SetParent(handlePoint, true);
        handle.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        handleInstalled = true;
        yield return new WaitForSeconds(seatPause);
        installing = false;
        if (!requireDoubleinteraction && targetObject)
            yield return SpinMechanism();
    }

    private IEnumerator SpinMechanism()
    {
        isSpinning = true;
        float elapsed = 0f;

        Quaternion wheelStart = transform.localRotation;

        Quaternion startRotation = targetObject.localRotation;
        Quaternion endRotation = startRotation * Quaternion.AngleAxis(targetObjectRotation, Vector3.forward);

        while (elapsed < spinDuration)
        {
            if (targetObject == null)
            {
                isSpinning = false;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / spinDuration);

            transform.localRotation = wheelStart * Quaternion.AngleAxis(rotationAmount * t, rotationAxis);

            targetObject.localRotation = Quaternion.Slerp(startRotation, endRotation, t);

            yield return null;
        }

        if (targetObject != null)
            targetObject.localRotation = endRotation;

        mechanismCompleted = true;
        isSpinning = false;

    }
}


