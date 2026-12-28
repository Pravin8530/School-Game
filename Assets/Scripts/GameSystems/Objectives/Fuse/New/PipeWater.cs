using UnityEngine;

// The cube array describes the reference route, including two fixed end ports.
// In the reference pose, each joint has a 90 degree X tilt.
[RequireComponent(typeof(FuseNew))]
public sealed class PipeWater : MonoBehaviour
{
    public MeshFilter channel;
    public LeverNew pump;
    public float metresPerSecond = 1.35f;

    FuseNew box;
    Mesh stream;
    MeshRenderer surface;
    MaterialPropertyBlock properties;
    Vector3[] centres, path, vertices;
    Vector2[] uv;
    int[] triangles, masks;
    int count;
    bool boosted;
    float filled, length;
    static readonly Quaternion InverseTilt = Quaternion.Euler(-90, 0, 0);
    static readonly int Fill = Shader.PropertyToID("_Fill");
    static readonly Vector3[] Directions = { Vector3.right, Vector3.up, Vector3.left, Vector3.down };

    void Awake()
    {
        box = GetComponent<FuseNew>();
        // Keep the original drawer coroutine and lever, bypass the legacy index check.
        box.enabled = false;
        int n = box.cubes.Length;
        centres = new Vector3[n];
        masks = new int[n];
        for (int i = 0; i < n; i++)
            centres[i] = box.cubes[i].transform.localPosition;

        path = new Vector3[n + 1];
        vertices = new Vector3[path.Length * 2];
        uv = new Vector2[vertices.Length];
        triangles = new int[n * 6];
        stream = new Mesh { name = "Connected water channel" };
        stream.MarkDynamic();
        channel.sharedMesh = stream;
        surface = channel.GetComponent<MeshRenderer>();
        properties = new MaterialPropertyBlock();
        RefreshRoute();
    }

    void OnDestroy()
    {
        if (!stream) return;
        if (Application.isPlaying) Destroy(stream);
        else DestroyImmediate(stream);
    }

    static int Port(Vector3 direction)
    {
        for (int i = 0; i < 4; i++)
            if (Vector3.Dot(direction, Directions[i]) > .999f) return 1 << i;
        return 0;
    }

    int Ports(int i)
    {
        var joint = box.cubes[i].transform;
        Quaternion rotation = joint.localRotation * InverseTilt;
        return Port(rotation * (centres[i-1] - centres[i]).normalized)
             | Port(rotation * (centres[i+1] - centres[i]).normalized);
    }

    void LateUpdate()
    {
        for (int i = 1; i < masks.Length - 1; i++)
            if (Ports(i) != masks[i]) { RefreshRoute(); break; }

        if (pump && pump.puzzleComplete && !boosted)
        {
            boosted = true;
            properties.SetFloat("_Speed", .85f);
            ApplyFill();
        }
        if (filled >= length) return;
        filled = Mathf.MoveTowards(filled, length, metresPerSecond * Time.deltaTime);
        ApplyFill();
    }

    void ApplyFill()
    {
        properties.SetFloat(Fill, filled);
        surface.SetPropertyBlock(properties);
    }

    void RefreshRoute()
    {
        int last = centres.Length - 1;
        for (int i = 1; i < last; i++) masks[i] = Ports(i);
        box.isSolved = false;
        count = 1;
        path[0] = centres[0];
        int current = 1;
        Vector3 travel = (centres[1] - centres[0]).normalized;
        while (count < last)
        {
            int entry = Port(-travel);
            if ((masks[current] & entry) == 0) break;
            int exit = masks[current] ^ entry;
            if (exit == 0) break;
            path[count++] = centres[current];
            travel = exit == 1 ? Vector3.right : exit == 2 ? Vector3.up :
                     exit == 4 ? Vector3.left : Vector3.down;
            Vector3 edge = centres[current] + travel * .1f;
            if ((edge - centres[last]).sqrMagnitude < .000025f)
            {
                path[count++] = centres[last];
                box.isSolved = true;
                break;
            }
            Vector3 next = edge + travel * .1f;
            int neighbour = 1;
            while (neighbour < last && (centres[neighbour] - next).sqrMagnitude > .000025f)
                neighbour++;
            if (neighbour == last || (masks[neighbour] & Port(-travel)) == 0)
            {
                path[count++] = edge;
                break;
            }
            current = neighbour;
        }
        BuildChannel();
    }

    // One ribbon per cabinet. Distance along the route drives the shader.
    void BuildChannel()
    {
        length = 0;
        stream.Clear();
        surface.enabled = count > 1;
        for (int i = 0; i < count && count > 1; i++)
        {
            Vector3 before = i == 0 ? path[1]-path[0] : path[i]-path[i-1];
            Vector3 after = i == count-1 ? before : path[i+1]-path[i];
            Vector3 normal = Vector3.Cross(Vector3.forward, before.normalized);
            Vector3 side = (normal + Vector3.Cross(Vector3.forward, after.normalized)).normalized;
            side *= .013f / Vector3.Dot(side, normal);
            if (i > 0) length += before.magnitude;
            int v = i * 2;
            vertices[v] = path[i] - side;
            vertices[v+1] = path[i] + side;
            uv[v] = new Vector2(length, 0);
            uv[v+1] = new Vector2(length, 1);
            if (i == 0) continue;
            int k = (i-1)*6;
            triangles[k] = v-2; triangles[k+1] = v; triangles[k+2] = v-1;
            triangles[k+3] = v-1; triangles[k+4] = v; triangles[k+5] = v+1;
        }
        if (count > 1)
        {
            stream.SetVertices(vertices, 0, count*2);
            stream.SetUVs(0, uv, 0, count*2);
            stream.SetTriangles(triangles, 0, (count-1)*6, 0);
        }
        filled = Mathf.Min(filled, length);
        ApplyFill();
    }
}

