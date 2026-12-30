using System.Collections;
using UnityEngine;

// Animation only. Pickable handles inventory and physics.
public static class PickupFlight
{
    public static IEnumerator Fly(Pickable item, Transform hand, Camera view)
    {
        Transform model = item.transform;
        Renderer visual = item.GetComponentInChildren<Renderer>();
        Vector3 start = model.TransformPoint(item.handPivot);
        Vector3 previous = start;
        Quaternion rotation = model.rotation;
        model.SetParent(hand, true);

        float duration = Mathf.Max(.05f, item.pickupDuration);
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float progress = elapsed / duration;
            MoveToHand(item, hand, view, start, rotation, progress);

            Vector3 grip = model.TransformPoint(item.handPivot);
            if (progress < .74f && Time.deltaTime > 0f)
            {
                Vector3 velocity = (grip - previous) / Time.deltaTime;
                Vector3 center = visual && visual.bounds.size.sqrMagnitude > 0 ? visual.bounds.center : grip;
                float radius = visual ? visual.bounds.extents.magnitude : .1f;
                PickupMotion.Draw(view, center, velocity, radius, item.motionStrength);
            }
            previous = grip;
            yield return null;
        }
        item.ApplyHandPose();
    }

    private static void MoveToHand(Pickable item, Transform hand, Camera view, Vector3 start, Quaternion rotation, float t)
    {
        // Reach slightly past the resting point, then settle forward.
        float reach = Mathf.SmoothStep(0, 1, t / .74f);
        float settle = Mathf.SmoothStep(0, 1, (t - .74f) / .26f);
        Vector3 forward = view ? view.transform.forward : hand.forward;
        Vector3 rest = hand.TransformPoint(item.holdPositionOffset);
        float depth = item.pullback;
        if (view)
        {
            float clearance = Vector3.Dot(rest - view.transform.position, forward) - view.nearClipPlane;
            depth = Mathf.Min(depth, Mathf.Max(0, clearance * .4f));
        }

        Vector3 grip = Vector3.Lerp(start, rest, reach);
        grip += Vector3.up * (4f * item.arcHeight * reach * (1f - reach));
        grip -= forward * (depth * reach * (1f - settle));

        Quaternion initial = Quaternion.Inverse(hand.rotation) * rotation;
        Quaternion target = Quaternion.Euler(item.holdRotationOffset);
        item.SetGrip(hand.InverseTransformPoint(grip), Quaternion.Slerp(initial, target, reach));
    }

}
