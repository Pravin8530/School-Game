using System.Collections;
using UnityEngine;

public static class SocketMotion
{
    public static IEnumerator Insert(GameObject item, Transform socket, float seconds)
    {
        if (item.TryGetComponent(out Rigidbody body)) Object.Destroy(body);
        if (item.TryGetComponent(out Collider hitbox)) hitbox.enabled = false;

        Transform part = item.transform;
        part.SetParent(null, true);
        Vector3 start = part.position;
        Quaternion rotation = part.rotation;

        // The imported sockets face along local Y. Older placeholders use Z.
        Vector3 outward = socket.name == "Spindle" || socket.name == "FuseSocket"
            ? -socket.up : socket.forward;
        if (Vector3.Dot(start - socket.position, outward) < 0) outward = -outward;
        bool cell = socket.GetComponent<Circuit>() != null;
        Vector3 approach = cell ? socket.position + Vector3.up * 0.16f
                                : socket.position + outward * 0.10f;

        for (float time = 0; time < seconds; time += Time.deltaTime)
        {
            float t = time / seconds;
            float align = Mathf.SmoothStep(0, 1, t / 0.72f);
            float push = Mathf.SmoothStep(0, 1, (t - 0.72f) / 0.28f);
            Vector3 position = Vector3.Lerp(start, approach, align);
            if (cell)
            {
                // Lift first, travel over the terminals, then lower the aligned cell.
                float lift = Mathf.SmoothStep(0, 1, t / 0.24f);
                position.y = Mathf.Lerp(start.y, Mathf.Max(start.y, approach.y), lift);
                if (start.y > approach.y) position.y = Mathf.Lerp(start.y, approach.y, align);
            }
            else position.y += 0.06f * Mathf.Sin(align * Mathf.PI);
            part.position = Vector3.Lerp(position, socket.position, push);
            part.rotation = Quaternion.Slerp(rotation, socket.rotation, align);
            yield return null;
        }

        part.SetParent(socket, true);
        part.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }
}

