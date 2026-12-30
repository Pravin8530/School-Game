using UnityEngine;
using UnityEngine.Rendering;

// A short exposure along the item's actual path, shared by all pickups.
public static class PickupMotion
{
    private const int Count = 5;
    private static readonly Vector3[] vertices = new Vector3[Count * 4];
    private static Mesh mesh;
    private static Material material;
    private static MaterialPropertyBlock properties;

    public static void Draw(Camera view, Vector3 center, Vector3 velocity, float radius, float strength)
    {
        if (!view || strength <= 0 || velocity.sqrMagnitude < .25f) return;
        var eye = view.transform;
        float depth = Vector3.Dot(center - eye.position, eye.forward);
        if (depth <= view.nearClipPlane) return;
        if (!mesh) Initialize();
        if (!material) return;

        // Project the last 65 ms of motion onto the plane through the item.
        Vector3 trail = Vector3.ClampMagnitude(-velocity * .065f, .55f);
        float oldDepth = depth + Vector3.Dot(trail, eye.forward);
        if (oldDepth <= view.nearClipPlane) return;
        float length = Mathf.Clamp(radius, depth * .07f, depth * .19f);
        float width = depth * .0022f;
        for (int i = 0; i < Count; i++)
        {
            float angle = i * (2 * Mathf.PI / Count) + .35f;
            Vector3 edge = eye.right * Mathf.Cos(angle) + eye.up * Mathf.Sin(angle);
            Vector3 head = edge * length * (i % 2 == 0 ? 1f : .8f);
            Vector3 tail = (center + head + trail - eye.position) * (depth / oldDepth)
                         - (center - eye.position);
            Vector3 path = Vector3.ClampMagnitude(tail - head, depth * .14f);
            Vector3 side = Vector3.Cross(path, eye.forward).normalized * width;
            head += path * (.05f * i);
            tail = head + path * (1f - .10f * i);
            int k = i * 4;
            vertices[k] = head - side;
            vertices[k + 1] = head + side;
            vertices[k + 2] = tail - side * .18f;
            vertices[k + 3] = tail + side * .18f;
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
        float speed = Mathf.InverseLerp(.5f, 4f, velocity.magnitude);
        properties.SetFloat("_Opacity", .36f * strength * speed);
        Graphics.DrawMesh(mesh, Matrix4x4.Translate(center), material, 0, view, 0, properties,
            ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
    }

    private static void Initialize()
    {
        var shader = Resources.Load<Shader>("SchoolPickupMotion");
        if (!shader) return;
        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        properties = new MaterialPropertyBlock();
        mesh = new Mesh { name = "Pickup motion", hideFlags = HideFlags.HideAndDontSave };
        mesh.MarkDynamic();
        var uv = new Vector2[Count * 4];
        var indices = new int[Count * 6];
        int[] corners = { 0, 2, 1, 1, 2, 3 };
        for (int i = 0; i < Count; i++)
        {
            for (int j = 0; j < 4; j++) uv[i * 4 + j] = new Vector2(j % 2, j / 2);
            for (int j = 0; j < 6; j++) indices[i * 6 + j] = i * 4 + corners[j];
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = indices;
    }
}
