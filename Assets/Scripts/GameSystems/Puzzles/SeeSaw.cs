using System.Collections;
using UnityEngine;

public class SeeSaw : MonoBehaviour
{
    public GameObject player;
    public Transform rocker;
    public GameObject startPoint, midPoint, endPoint;
    [Min(.5f)] public float duriation = 2f;
    public float tilt = 20f;
    public float clearance = 2.5f;

    [Header("Seesaw motion")]
    [Range(.4f,.8f)] public float throwTime = .54f;
    [Range(.12f,.32f)] public float kickTime = .19f;
    private float weight;
    private Quaternion rest;

    private CharacterController controller;
    private bool launching;

    void Awake()
    {
        if (rocker) rest = rocker.localRotation;
        if (player) controller = player.GetComponent<CharacterController>();
    }

    void FixedUpdate()
    {
        if (launching || !rocker) return;
        float target = StandingSide() * 1.5f;
        weight = Mathf.MoveTowards(weight, target, 9f * Time.fixedDeltaTime);
        rocker.localRotation = rest * Quaternion.Euler(weight, 0, 0);
    }

    // The lowered end is the standing platform.
    int StandingSide()
    {
        if (launching || !controller || !controller.enabled || !rocker) return 0;
        Vector3 feet = controller.bounds.center - Vector3.up * controller.bounds.extents.y;
        Vector3 local = rocker.InverseTransformPoint(feet);
        if (Mathf.Abs(local.x) > .82f || Mathf.Abs(local.z) < .99f || Mathf.Abs(local.z) > 1.66f) return 0;
        if (Mathf.Abs(local.y - .06f) > .14f || local.z * rocker.forward.y >= 0) return 0;
        return local.z > 0 ? 1 : -1;
    }

    // Only help throws aimed at the raised seats. Slow items otherwise fall short.
    public void AimThrow(Rigidbody item, Vector3 hit)
    {
        int side = StandingSide();
        if (side == 0) return;
        Vector3 local = rocker.InverseTransformPoint(hit);
        if (local.z * side > -1f || !item.useGravity) return;
        Vector3 target = rocker.TransformPoint(Mathf.Sign(local.x)*.42f, .08f, -side*1.32f);
        float time = throwTime;
        item.angularVelocity = rocker.right * (side * 5f);
        item.linearVelocity = (target - item.position) / time - Physics.gravity * (time * .5f);
    }

    void OnCollisionEnter(Collision hit)
    {
        if (!hit.rigidbody || !hit.rigidbody.TryGetComponent<Pickable>(out var item) || item.isPickedup) return;
        int side = StandingSide();
        if (side == 0 || !endPoint || hit.contactCount == 0) return;
        Vector3 contact = rocker.InverseTransformPoint(hit.GetContact(0).point);
        if (contact.z * side < -1f && contact.y > .015f)
            StartCoroutine(JumpRoutine(side, hit.rigidbody, item));
    }

    // Two diminishing swings after the weight hits the bottom.
    float SwingAngle(float t)
    {
        if (t < .38f) return Mathf.SmoothStep(-tilt, tilt, t / .38f);
        if (t < .65f) return Mathf.SmoothStep(tilt, -tilt * .45f, (t - .38f) / .27f);
        if (t < .89f) return Mathf.SmoothStep(-tilt * .45f, tilt, (t - .65f) / .24f);
        if (t < 1.1f) return Mathf.SmoothStep(tilt, tilt * .55f, (t - .89f) / .21f);
        return Mathf.SmoothStep(tilt * .55f, tilt, (t - 1.1f) / .2f);
    }

    IEnumerator JumpRoutine(int side, Rigidbody body, Pickable item)
    {
        launching = true;
        var movement = player.GetComponent<StarterAssets.FirstPersonController>();
        bool walking = movement && movement.enabled;
        Vector3 feet = controller.bounds.center - Vector3.up * controller.bounds.extents.y;
        Vector3 playerOffset = player.transform.position - feet;
        Vector3 footAnchor = rocker.InverseTransformPoint(feet);
        Vector3 itemAnchor = rocker.InverseTransformPoint(body.position);
        Quaternion itemRotation = Quaternion.Inverse(rocker.rotation) * body.rotation;
        Quaternion loaded = rocker.localRotation;
        Quaternion kick = Quaternion.Euler(-side * tilt, 0, 0);
        if (walking) movement.enabled = false;
        controller.enabled = false;
        body.isKinematic = true;
        try
        {
            // Carry both ends together until the player's feet leave the seat.
            for (float time = 0; time < kickTime; time += Time.deltaTime)
            {
                float t = time / kickTime;
                rocker.localRotation = Quaternion.Slerp(loaded, kick, t * t);
                player.transform.position = rocker.TransformPoint(footAnchor) + playerOffset;
                if (body && item && !item.isPickedup)
                {
                    body.position = rocker.TransformPoint(itemAnchor);
                    body.rotation = rocker.rotation * itemRotation;
                }
                yield return null;
            }

            rocker.localRotation = kick;
            Vector3 start = rocker.TransformPoint(footAnchor) + playerOffset;
            if (body && item && !item.isPickedup)
            {
                body.position = rocker.TransformPoint(itemAnchor);
                body.isKinematic = false;
                body.linearVelocity = Vector3.up * 1.8f - transform.forward * side * 1.4f;
            }

            Vector3 end = endPoint.transform.position;
            Vector3 bend = midPoint ? midPoint.transform.position : (start + end) / 2;
            for (float time = 0; time < duriation; time += Time.deltaTime)
            {
                rocker.localRotation = Quaternion.Euler(side * SwingAngle(time), 0, 0);
                float t = time / duriation;
                Vector3 point = Vector3.Lerp(Vector3.Lerp(start, bend, t), Vector3.Lerp(bend, end, t), t);
                float rise = Mathf.Clamp01(t / .55f);
                point.y = Mathf.Lerp(start.y, end.y, 1 - (1-rise)*(1-rise)) + clearance * 4*t*(1-t);
                player.transform.position = point;
                yield return null;
            }
            player.transform.position = end;
        }
        finally
        {
            if (body && item && !item.isPickedup && body.isKinematic) body.isKinematic = false;
            weight = 0;
            rocker.localRotation = rest;
            controller.enabled = true;
            if (walking) movement.enabled = true;
            launching = false;
        }
    }
}
