using UnityEngine;
using System.Collections;

public class MainGateLock : MonoBehaviour, IInteractables
{ 

   public enum GateDirection
    {
        forward,
        backward,
        up,
        down,
        left,
        right
    }

    public int Priority => 1;

    [Header("References")]
    public Transform KeyPoint;
    public Transform spinningPart;
    public Transform gate;
    [Header("Wheel")]
    public float spinDuration = 2f;
    public float rotationAmount = 360f;
    public Vector3 rotationAxis ;
    public GateDirection gateDirection = GateDirection.forward;
    public Vector3[] openDirection = { Vector3.forward, Vector3.back, Vector3.up, Vector3.down, Vector3.left, Vector3.right };

    [Header("Gate")]
    public float gateOpenPosition = 3f;
    public float gateOpenDuration = 3f;

    [Header("Key insertion")]
    [Min(.1f)] public float insertDuration = 1.05f;
    [Min(0f)] public float lift = .075f;
    [Min(0f)] public float seatPause = .12f;
    private bool installing;
    private bool handleInstalled;
    private bool isSpinning;
    private bool gateOpened;
 
    [SerializeField] private bool requireDoubleinteraction;

    public void Interact(InventoryNew inventory)
    {
        if (inventory == null || installing || !spinningPart || !gate)
            return;


        if (!handleInstalled)
        {
            ItemData itemData = inventory.HeldItem;

            if (itemData == null || itemData.itemName != "MainGateKey")
            {
                return;
            }

            if (KeyPoint == null)
            {
                return;
            }

            GameObject handle = inventory.HeldObject;

            if (handle == null)
                return;

            inventory.RemoveHeldItem(handle);

            Rigidbody rb = handle.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Destroy(rb);
            }

            Collider collider = handle.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            installing = true;
            StartCoroutine(InsertKey(handle.transform));
            return;
        }

        if (isSpinning || gateOpened)
            return;

        if (spinningPart == null)
        {
            return;
        }

        if (gate == null)
        {
            return;
        }
        if (requireDoubleinteraction == true)
        {
            StartCoroutine(SpinMechanism());
        }
      
    }

    private IEnumerator InsertKey(Transform key)
    {
        key.SetParent(null, true);
        Vector3 start = key.position;
        Quaternion initial = key.rotation;
        float height = Mathf.Min(lift, Vector3.Distance(start, KeyPoint.position) * .15f);
        float duration = Mathf.Max(.1f, insertDuration);
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            if (!key || !KeyPoint)
            {
                installing = false;
                yield break;
            }
            float t = elapsed / duration;
            float travel = Mathf.SmoothStep(0f, 1f, t);
            float align = Mathf.SmoothStep(0f, 1f, t / .78f);
            Vector3 arc = Vector3.up * (height * 4f * travel * (1f - travel));
            key.SetPositionAndRotation(Vector3.Lerp(start, KeyPoint.position, travel) + arc,
                Quaternion.Slerp(initial, KeyPoint.rotation, align));
            yield return null;
        }

        key.SetParent(KeyPoint, true);
        key.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        handleInstalled = true;
        yield return new WaitForSeconds(seatPause);
        installing = false;
        if (!requireDoubleinteraction && gate)
            yield return SpinMechanism();
    }

    private IEnumerator SpinMechanism()
    { 
       GameEventBus.Publish(gameEventType.OnGateOpend, "main gate opend"); 
        isSpinning = true;
    
        float elapsed = 0f;

        Quaternion startRotation = spinningPart.localRotation;
        float duration = Mathf.Max(.01f, spinDuration);
        Vector3 startPosition = gate.localPosition;
        Vector3 endPosition = startPosition + openDirection[(int)gateDirection] * gateOpenPosition;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            spinningPart.localRotation = startRotation * Quaternion.Euler(rotationAxis * (rotationAmount * t));
            gate.localPosition = Vector3.Lerp(startPosition, endPosition, t);

            yield return null;
        }
        gate.localPosition = endPosition;
        gateOpened = true;
        isSpinning = false;    
    }

    
}


