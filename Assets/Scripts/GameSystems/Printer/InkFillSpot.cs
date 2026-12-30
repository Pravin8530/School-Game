using UnityEngine;
using System.Collections;

public class InkFillSpot : MonoBehaviour, IInteractables
{
    public int Priority => 1;
    public Transform handlePoint;
    [Min(.1f)] public float approachSeconds = 1.05f;
    [Min(0)] public float lift = .12f;
    [Min(0)] public float settleSeconds = .12f;
    [Min(.1f)] public float pourSeconds = 2.2f;
    bool busy;

    public void Interact(InventoryNew inventory)
    {
        if (busy || !inventory || !handlePoint || !inventory.HeldItem ||
            inventory.HeldItem.itemName != "Ink") return;
        GameObject bottle = inventory.HeldObject;
        if (!bottle || !inventory.RemoveHeldItem(bottle)) return;
        busy = true;
        if (PlayerStateManager.Instance && PlayerStateManager.Instance.currentState ==
            PlayerStateManager.PlayerState.HoldingItem)
            PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);
        var rb = bottle.GetComponent<Rigidbody>();
        if (rb) { rb.useGravity = false; rb.isKinematic = true; }
        foreach (var hit in bottle.GetComponentsInChildren<Collider>(true)) hit.enabled = false;
        StartCoroutine(Refill(bottle.transform));
    }

    IEnumerator Refill(Transform bottle)
    {
        bottle.SetParent(null, true);
        var liquid = bottle.GetComponentInChildren<ReactiveInk>();
        Vector3 start = bottle.position;
        Quaternion rotation = bottle.rotation;
        float duration = Mathf.Max(.1f, approachSeconds);
        // The bottle's base is the origin and local +Z points out of the nozzle.
        float height = .1108f * bottle.lossyScale.z / 100f;
        Vector3 Dock() => handlePoint.position + Vector3.up * (height - .1108f);
        for (float time = 0; time < duration; time += Time.deltaTime)
        {
            float t = time / duration;
            float move = Mathf.SmoothStep(0, 1, t / .80f);
            float tilt = Mathf.SmoothStep(0, 1, t / .78f);
            float lower = Mathf.SmoothStep(0, 1, (t - .73f) / .27f);
            Vector3 above = Dock() + Vector3.up * lift;
            bottle.SetPositionAndRotation(Vector3.Lerp(start, above, move) - Vector3.up * (lower * lift),
                Quaternion.Slerp(rotation, handlePoint.rotation, tilt));
            yield return null;
        }
        bottle.SetPositionAndRotation(Dock(), handlePoint.rotation);
        bottle.SetParent(handlePoint, true);
        yield return new WaitForSeconds(settleSeconds);
        float amount = liquid ? liquid.fill : 1f;
        if (liquid) liquid.StopDrain();
        for (float time = 0; time < pourSeconds; time += Time.deltaTime)
        {
            if (liquid) liquid.SetFill(amount * (1 - Mathf.SmoothStep(0, 1, time / pourSeconds)));
            yield return null;
        }
        if (liquid) liquid.SetFill(0);
        GameEventBus.Publish(gameEventType.InkCollected, "Ink filled in the printer!");
    }
}
