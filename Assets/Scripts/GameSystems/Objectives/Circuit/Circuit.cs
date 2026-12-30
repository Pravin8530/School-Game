using System.Collections;
using UnityEngine;

public class Circuit : MonoBehaviour, IInteractables
{
    public int priority = 1;
    public int Priority => priority;
    public Transform hand;
    public Transform drawer;
    public Transform openDrawerPos;
    public bool hasCell;

    [Min(0.1f)] public float insertSeconds = 0.9f;
    [Min(0.1f)] public float drawerSeconds = 2f;
    private bool installing;
    private Material current;

    void Start()
    {
        if (hasCell) StartCoroutine(PowerOn());
    }

    public void Interact(InventoryNew inventory)
    {
        if (installing || hasCell || !inventory || !drawer || !openDrawerPos) return;
        GameObject cell = inventory.HeldObject;
        if (!cell || cell.name != "Cell") return;

        installing = true;
        inventory.RemoveHeldItem(cell);
        StartCoroutine(Install(cell));
    }

    private IEnumerator Install(GameObject cell)
    {
        yield return SocketMotion.Insert(cell, transform, insertSeconds);
        hasCell = true;
        installing = false;
        yield return PowerOn();
    }

    private IEnumerator PowerOn()
    {
        if (transform.parent && transform.parent.Find("LabBox"))
        {
            StartCoroutine(ChargeCoil());
            yield return new WaitForSeconds(0.45f);
        }

        Vector3 start = drawer.position;
        Vector3 end = openDrawerPos.position;
        for (float time = 0; time < drawerSeconds; time += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0, 1, time / drawerSeconds);
            drawer.position = Vector3.Lerp(start, end, t);
            yield return null;
        }
        drawer.position = end;
    }

    private IEnumerator ChargeCoil()
    {
        Shader shader = Resources.Load<Shader>("SchoolFuseGlow");
        if (!shader) yield break;

        current = new Material(shader);
        var wire = new GameObject("Coil current").AddComponent<LineRenderer>();
        wire.transform.SetParent(transform.parent, false);
        wire.useWorldSpace = false;
        wire.sharedMaterial = current;
        wire.widthMultiplier = 0.0028f;
        wire.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Local metres on the Jhatka lab model. Each copper winding is 7.8 mm apart.
        const int turns = 14;
        const int steps = turns * 16;
        var points = new Vector3[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float turn = i / 16f;
            float angle = turn * 2 * Mathf.PI;
            points[i] = new Vector3(0.0149f - turn * 0.0078f,
                0.15f + 0.024f * Mathf.Cos(angle), 0.024f * Mathf.Sin(angle));
        }

        wire.positionCount = 0;
        for (float time = 0; time < drawerSeconds + 0.45f; time += Time.deltaTime)
        {
            int count = 1 + Mathf.RoundToInt(steps * Mathf.Clamp01(time / 0.45f));
            int first = wire.positionCount;
            wire.positionCount = count;
            for (int i = first; i < count; i++) wire.SetPosition(i, points[i]);

            float pulse = 0.5f + 0.5f * Mathf.Sin(time * 22f);
            current.SetColor("_EmissionColor", new Color(0.3f + pulse, 2 + pulse, 5, 1));
            yield return null;
        }
        wire.positionCount = points.Length;
        wire.SetPositions(points);
        current.SetColor("_EmissionColor", new Color(0.05f, 0.55f, 1.2f, 1));
    }

    void OnDestroy()
    {
        if (current) Destroy(current);
    }
}
