using System.Collections;
using UnityEngine;

public class Window : MonoBehaviour
{
    public Rigidbody[] shards;
    public bool isWindowBroken;
    [SerializeField, Min(0)] float breakThreshold = 3f;
    [SerializeField, Range(0, 48)] int glassFlecks = 24;
    [SerializeField, Min(0)] float debrisLifetime = 5f;

    void OnCollisionEnter(Collision hit)
    {
        if (isWindowBroken || hit.relativeVelocity.sqrMagnitude < breakThreshold * breakThreshold) return;
        if (hit.contactCount == 0) { WindowBreak(); return; }
        ContactPoint contact = hit.GetContact(0);
        // On this pane the contact normal points away from the incoming object.
        BreakAt(contact.point, contact.normal, hit.relativeVelocity.magnitude);
    }

    // Existing scripted breaks still work without collision data.
    public void WindowBreak()
    {
        if (isWindowBroken) return;
        var box = GetComponent<BoxCollider>();
        BreakAt(box ? box.bounds.center : transform.position, -transform.right, 5f);
    }

    void BreakAt(Vector3 point, Vector3 direction, float speed)
    {
        if (isWindowBroken) return;
        isWindowBroken = true;
        var box = GetComponent<BoxCollider>();
        if (box) box.isTrigger = true;
        Vector3 normal = Vector3.Dot(direction, transform.right) > 0 ? transform.right : -transform.right;
        float power = Mathf.Clamp(speed * .65f, 2.3f, 7f);
        Release(point, normal, power);
        if (debrisLifetime > 0) StartCoroutine(Settle());
        if (AddressablesAudioManager.Instance)
            AddressablesAudioManager.Instance.PlaySfxAtPosition("WindowBreaking", transform.position);
        var sound = FindFirstObjectByType<SoundManager>();
        if (sound) sound.MakeNoise(transform.position, 15f, true, Color.green);
    }

    void Release(Vector3 point, Vector3 normal, float power)
    {
        Material glass = null;
        foreach (var body in shards)
        {
            if (!body) continue;
            if (!glass && body.TryGetComponent<Renderer>(out var renderer))
                glass = renderer.sharedMaterial;

            Vector3 offset = Vector3.ProjectOnPlane(body.worldCenterOfMass - point, normal);
            float weight = 1f / (1f + offset.magnitude * 1.8f);
            Vector3 push = normal * (power * weight + .55f)
                         + offset.normalized * (weight * 2.2f)
                         + Random.insideUnitSphere * .55f;
            body.isKinematic = false;
            body.linearVelocity = push;
            body.angularVelocity = Random.onUnitSphere * Random.Range(3f, 9f);
        }
        if (glass && glassFlecks > 0) Burst(point, normal, glass, power);
    }

    Mesh chip;
    Material glint;

    void Burst(Vector3 point, Vector3 normal, Material glass, float power)
    {
        var fx = new GameObject("Impact glass");
        fx.transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal));
        var ps = fx.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = .8f;
        main.maxParticles = glassFlecks;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.22f, .67f);
        main.startSize = new ParticleSystem.MinMaxCurve(.012f, .048f);
        main.gravityModifier = 1f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0,1,1,0));
        var render = fx.GetComponent<ParticleSystemRenderer>();
        chip = new Mesh { name = "Glass fleck" };
        chip.vertices = new[] { new Vector3(-.25f,-.4f,0),new Vector3(.22f,-.17f,0),new Vector3(.1f,.6f,0) };
        chip.triangles = new[] { 0,1,2 };
        chip.RecalculateNormals();
        glint = new Material(glass);
        if (glint.HasProperty("_BaseColor")) glint.SetColor("_BaseColor", new Color(.72f,.92f,1f,.8f));
        if (glint.HasProperty("_Cull")) glint.SetFloat("_Cull",0);
        render.renderMode = ParticleSystemRenderMode.Mesh;
        render.mesh = chip;
        render.sharedMaterial = glint;
        render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        for (int i=0; i<glassFlecks; i++)
        {
            var p = new ParticleSystem.EmitParams {
                position = point + Random.insideUnitSphere * .035f,
                velocity = normal * Random.Range(-.9f, power * .7f) + Random.insideUnitSphere * 2.5f + Vector3.up,
                rotation3D = Random.insideUnitSphere * 180f,
                angularVelocity3D = Random.insideUnitSphere * 720f
            };
            ps.Emit(p,1);
        }
        Destroy(fx,1f);
        Destroy(chip,1f);
        Destroy(glint,1f);
    }

    IEnumerator Settle()
    {
        yield return new WaitForSeconds(debrisLifetime);
        foreach (var body in shards)
        {
            if (!body) continue;
            body.isKinematic = true;
            body.detectCollisions = false;
        }
    }
}
