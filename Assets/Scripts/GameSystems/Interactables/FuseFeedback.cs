using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuseFeedback : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Shader glow;

    private Material Tint(Color color)
    {
        Material material = new Material(glow);
        material.SetColor("_EmissionColor", color);
        materials.Add(material);
        return material;
    }

    void Awake()
    {
        glow = Resources.Load<Shader>("SchoolFuseGlow");
        if (!glow) return;

        // Replace only the glass slot. The original scene shares it with the lamps.
        foreach (MeshRenderer mesh in GetComponentsInChildren<MeshRenderer>(true))
        {
            if (mesh.name != "GlassFuse15A") continue;
            Material[] slots = mesh.sharedMaterials;
            if (slots.Length < 2) continue;
            slots[1] = Tint(new Color(0.35f, 0.72f, 0.88f, 0.14f));
            slots[1].renderQueue = 3000;
            mesh.sharedMaterials = slots;
        }
    }

    public void PowerOn(Transform socket)
    {
        if (!glow) return;
        foreach (MeshRenderer lamp in GetComponentsInChildren<MeshRenderer>(true))
        {
            switch (lamp.name)
            {
                case "Lamp_R": lamp.sharedMaterial = Tint(new Color(4, 0.04f, 0.01f)); break;
                case "Lamp_Y": lamp.sharedMaterial = Tint(new Color(4, 1.9f, 0.03f)); break;
                case "Lamp_B": lamp.sharedMaterial = Tint(new Color(0.05f, 1, 4)); break;
            }
        }

        Material hot = Tint(new Color(6, 2.4f, 0.45f));
        Burst(socket.position + socket.right * 0.052f, hot);
        Burst(socket.position - socket.right * 0.052f, hot);
        StartCoroutine(Flash(socket));
    }

    private IEnumerator Flash(Transform socket)
    {
        LineRenderer arc = new GameObject("Fuse filament").AddComponent<LineRenderer>();
        arc.transform.SetParent(transform, false);
        arc.sharedMaterial = Tint(new Color(2, 5, 8));
        arc.positionCount = 7;
        arc.widthMultiplier = 0.003f;
        arc.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (int pulse = 0; pulse < 6; pulse++)
        {
            for (int i = 0; i <= 6; i++)
            {
                float offset = i == 0 || i == 6 ? 0 : Random.Range(-0.008f, 0.008f);
                Vector3 point = socket.position + socket.right * ((i - 3) * 0.013f);
                arc.SetPosition(i, point - socket.up * 0.006f + Vector3.up * offset);
            }
            arc.enabled = pulse != 2;
            yield return new WaitForSeconds(0.045f);
        }
        Destroy(arc.gameObject);
    }

    private void Burst(Vector3 contact, Material hot)
    {
        GameObject effect = new GameObject("Contact sparks");
        effect.transform.position = contact;
        ParticleSystem sparks = effect.AddComponent<ParticleSystem>();
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = sparks.main;
        main.loop = false;
        main.duration = 2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.34f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.15f);
        main.startSize = 0.0025f;
        main.gravityModifier = 0.48f;
        var emission = sparks.emission;
        emission.enabled = false;
        var shape = sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.008f;
        var streak = sparks.GetComponent<ParticleSystemRenderer>();
        streak.sharedMaterial = hot;
        streak.renderMode = ParticleSystemRenderMode.Stretch;
        streak.velocityScale = 0.024f;
        sparks.Play();
        sparks.Emit(16);
        Destroy(effect, 2f);
    }

    void OnDestroy()
    {
        foreach (Material material in materials) Destroy(material);
    }
}
