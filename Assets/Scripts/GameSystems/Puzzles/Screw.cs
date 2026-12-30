using UnityEngine;
using System.Collections;

public class Screw : MonoBehaviour, IInteractables
{
    private int priority = 1;
    public int Priority => priority;

    public Transform handlePoint;
    private bool handleInstalled;
    public HingeJoint hingeJoint; 

    public void Interact(InventoryNew inventory)
    {
        if (inventory == null || handleInstalled) return;

        ItemData itemData = inventory.HeldItem;
        if (itemData == null || itemData.itemName != "Pencil") return;
        if (handlePoint == null) return;

        GameObject handle = inventory.HeldObject;
        if (handle == null || handle.transform.parent != inventory.hand) return;

       //Og Pos
        Transform originalParent = handle.transform.parent;
        Vector3 originalLocalPos = handle.transform.localPosition;
        Quaternion originalLocalRot = handle.transform.localRotation;

        Collider col = handle.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        handle.transform.SetParent(handlePoint);
        handleInstalled = true;

        StartCoroutine(ScrewSequence(handle, originalParent, originalLocalPos, originalLocalRot, col));
    }

    private IEnumerator ScrewSequence(
        GameObject handle, 
        Transform originalParent, 
        Vector3 originalLocalPos, 
        Quaternion originalLocalRot,
        Collider col)
    {
        float moveSpeed = 3f;
        float alignSpeed = 360f;

        while (Vector3.Distance(handle.transform.localPosition, Vector3.zero) > 0.001f ||
               Quaternion.Angle(handle.transform.localRotation, Quaternion.identity) > 0.1f)
        {
            handle.transform.localPosition = Vector3.MoveTowards(handle.transform.localPosition, Vector3.zero, moveSpeed * Time.deltaTime);
            handle.transform.localRotation = Quaternion.RotateTowards(handle.transform.localRotation, Quaternion.identity, alignSpeed * Time.deltaTime);
            yield return null;
        }

        handle.transform.localPosition = Vector3.zero;
        handle.transform.localRotation = Quaternion.identity;

        float rotationSpeed = 360f;
        float targetRotation = 720f;
        float currentRotation = 0f;

        while (currentRotation < targetRotation)
        {
            float rotationStep = Mathf.Min(rotationSpeed * Time.deltaTime, targetRotation - currentRotation);
            handle.transform.localRotation = Quaternion.AngleAxis(-(currentRotation + rotationStep), Vector3.right);
            currentRotation += rotationStep;
            yield return null;
        }
        
        handle.transform.SetParent(originalParent);

        while (Vector3.Distance(handle.transform.localPosition, originalLocalPos) > 0.001f ||
               Quaternion.Angle(handle.transform.localRotation, originalLocalRot) > 0.1f)
        {
            handle.transform.localPosition = Vector3.MoveTowards(handle.transform.localPosition, originalLocalPos, moveSpeed * Time.deltaTime);
            handle.transform.localRotation = Quaternion.RotateTowards(handle.transform.localRotation, originalLocalRot, alignSpeed * Time.deltaTime);
            yield return null;
        }

        handle.transform.localPosition = originalLocalPos;
        handle.transform.localRotation = originalLocalRot;
        if (col != null) col.enabled = true;
                Destroy(gameObject); 
                Destroy(hingeJoint); 

    }
}

